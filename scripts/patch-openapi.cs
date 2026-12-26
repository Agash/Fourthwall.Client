// Corrects Fourthwall's published contracts before Kiota generates the clients. What the contract leaves open would
// otherwise reach the client untyped, or not at all.
//
// - A base schema that declares nothing cannot be generated, and adds nothing to the schemas that extend it.
// - Two paths that differ only in a path parameter's name have the same signature, which OpenAPI forbids. Their
//   operations move under the first path.
// - The Storefront API's token is a query parameter of every operation; the client's authentication adds it.
// - A union says which schema a value has through a discriminator. Where the schemas name their "type" but the union
//   does not say so, it is added. Where the schemas are written into the union or nothing tells them apart, they
//   become one object with the properties of all of them.
// - Kiota has no type for a map. Maps become free-form values, which keep what they hold.
// - "date_time" is meant to be "date-time", and "testMode" is a boolean.
//
// Usage: dotnet run scripts/patch-openapi.cs -- <input.json> <output.json>

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

if (args.Length != 2)
{
    Console.Error.WriteLine(
        "Usage: dotnet run scripts/patch-openapi.cs -- <input.json> <output.json>"
    );
    return 1;
}

const string SchemaPrefix = "#/components/schemas/";
JsonObject root = JsonNode.Parse(File.ReadAllText(args[0]))!.AsObject();
JsonObject schemas = root["components"]!["schemas"]!.AsObject();
JsonObject paths = root["paths"]!.AsObject();

DropEmptyBases();
if (!MergeEqualPaths())
{
    return 1;
}

DropStorefrontToken();
Correct(root["paths"]);
Correct(root["webhooks"]);
Correct(schemas);

JsonSerializerOptions options = new()
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};
File.WriteAllText(args[1], root.ToJsonString(options) + "\n");
return 0;

void DropEmptyBases()
{
    string[] shapes = ["type", "$ref", "oneOf", "anyOf", "allOf", "enum", "properties"];
    HashSet<string> empty = schemas
        .Where(s => s.Value is JsonObject definition && !shapes.Any(definition.ContainsKey))
        .Select(static s => SchemaPrefix + s.Key)
        .ToHashSet(StringComparer.Ordinal);
    foreach ((string name, JsonNode? schema) in schemas)
    {
        if (
            schema?["allOf"] is JsonArray parts
            && parts.RemoveAll(part => RefOf(part) is { } target && empty.Contains(target)) > 0
        )
        {
            Console.WriteLine($"Dropped the empty base of {name}");
        }
    }
}

bool MergeEqualPaths()
{
    Regex parameter = new(@"\{([^}]*)\}");
    Dictionary<string, string> firstBySignature = new(StringComparer.Ordinal);
    foreach (string path in paths.Select(static p => p.Key).ToArray())
    {
        string signature = parameter.Replace(path, "{}");
        if (firstBySignature.TryAdd(signature, path))
        {
            continue;
        }

        string target = firstBySignature[signature];
        string[] to = [.. parameter.Matches(target).Select(static m => m.Groups[1].Value)];
        Dictionary<string, string> renames = parameter
            .Matches(path)
            .Select((m, i) => (From: m.Groups[1].Value, To: to[i]))
            .ToDictionary(static r => r.From, static r => r.To, StringComparer.Ordinal);

        JsonObject operations = paths[path]!.AsObject();
        foreach (string method in operations.Select(static o => o.Key).ToArray())
        {
            if (paths[target]!.AsObject().ContainsKey(method))
            {
                Console.Error.WriteLine($"{path} and {target} both declare {method}.");
                return false;
            }

            JsonNode operation = operations[method]!.DeepClone();
            if (operation is JsonObject && operation["parameters"] is JsonArray parameters)
            {
                foreach (JsonNode? p in parameters)
                {
                    if (
                        p?["in"]?.GetValue<string>() == "path"
                        && renames.TryGetValue(p["name"]!.GetValue<string>(), out string? renamed)
                    )
                    {
                        p["name"] = renamed;
                    }
                }
            }

            paths[target]![method] = operation;
            Console.WriteLine($"Moved {method} {path} to {target}");
        }

        _ = paths.Remove(path);
    }

    return true;
}

void DropStorefrontToken()
{
    foreach ((_, JsonNode? operations) in paths)
    {
        foreach ((_, JsonNode? operation) in operations!.AsObject())
        {
            if (operation is JsonObject && operation["parameters"] is JsonArray parameters)
            {
                _ = parameters.RemoveAll(static p =>
                    p?["name"]?.GetValue<string>() == "storefront_token"
                );
            }
        }
    }
}

// Inner schemas first, so that a union inside a union is already one object when the outer one is read.
void Correct(JsonNode? node)
{
    if (node is JsonArray items)
    {
        foreach (JsonNode? item in items)
        {
            Correct(item);
        }
    }

    if (node is not JsonObject schema)
    {
        return;
    }

    foreach ((string key, JsonNode? value) in schema.ToArray())
    {
        if (key is not ("example" or "examples"))
        {
            Correct(value);
        }
    }

    if (TextOf(schema["format"]) == "date_time")
    {
        schema["format"] = "date-time";
    }

    if (schema["properties"] is JsonObject properties)
    {
        foreach ((string name, JsonNode? property) in properties)
        {
            if (name == "testMode" && property is JsonObject flag && !flag.ContainsKey("type"))
            {
                flag["type"] = "boolean";
            }
        }
    }

    bool isMap = schema["additionalProperties"] is JsonObject;
    if (isMap || IsBareObject(schema))
    {
        _ = schema.Remove("type");
        _ = schema.Remove("additionalProperties");
    }

    if (schema["oneOf"] is JsonArray union)
    {
        CorrectUnion(schema, union);
    }
}

void CorrectUnion(JsonObject schema, JsonArray union)
{
    // A page of results or, from an older version, the bare list.
    if (union.FirstOrDefault(static v => TextOf(v?["type"]) == "array") is { } list)
    {
        _ = union.Remove(list);
        JsonNode page = union.Single()!.DeepClone();
        _ = schema.Remove("oneOf");
        schema["$ref"] = page["$ref"]!.DeepClone();
        return;
    }

    if (union.All(static v => RefOf(v) is not null))
    {
        if (union.All(v => HasDiscriminator(Resolve(v))))
        {
            return;
        }

        string?[] types = [.. union.Select(v => TypeNameOf(Resolve(v)))];
        if (types.All(static type => type is not null))
        {
            JsonObject mapping = [];
            for (int i = 0; i < types.Length; i++)
            {
                mapping[types[i]!] = RefOf(union[i]);
            }

            schema["discriminator"] = new JsonObject
            {
                ["propertyName"] = "type",
                ["mapping"] = mapping,
            };
            return;
        }
    }

    JsonObject all = [];
    foreach (JsonNode? variant in union)
    {
        foreach ((string name, JsonNode? property) in PropertiesOf(Resolve(variant)))
        {
            if (all[name] is not JsonObject known)
            {
                all[name] = property?.DeepClone();
            }
            else if (known["enum"] is JsonArray values && property?["enum"] is JsonArray more)
            {
                foreach (JsonNode? value in more)
                {
                    if (!values.Any(v => JsonNode.DeepEquals(v, value)))
                    {
                        values.Add(value?.DeepClone());
                    }
                }
            }
        }
    }

    _ = schema.Remove("oneOf");
    _ = schema.Remove("discriminator");
    schema["type"] = "object";
    schema["properties"] = all;
}

static bool IsBareObject(JsonObject schema) =>
    TextOf(schema["type"]) == "object"
    && !schema.ContainsKey("properties")
    && !schema.ContainsKey("allOf")
    && !schema.ContainsKey("oneOf")
    && !schema.ContainsKey("anyOf");

bool HasDiscriminator(JsonObject schema) =>
    schema.ContainsKey("discriminator")
    || (schema["allOf"] is JsonArray parts && parts.Any(part => HasDiscriminator(Resolve(part))));

static string? TypeNameOf(JsonObject schema) =>
    schema["properties"]?["type"]?["enum"] is JsonArray { Count: 1 } values
        ? TextOf(values[0])
        : null;

IEnumerable<KeyValuePair<string, JsonNode?>> PropertiesOf(JsonObject schema) =>
    (schema["properties"]?.AsObject() ?? []).Concat(
        (schema["allOf"]?.AsArray() ?? []).SelectMany(part => PropertiesOf(Resolve(part)))
    );

JsonObject Resolve(JsonNode? schema) =>
    RefOf(schema) is { } target
        ? schemas[target[SchemaPrefix.Length..]]!.AsObject()
        : schema!.AsObject();

static string? RefOf(JsonNode? schema) => schema is JsonObject ? TextOf(schema["$ref"]) : null;

static string? TextOf(JsonNode? node) =>
    node is JsonValue value && value.TryGetValue(out string? text) ? text : null;
