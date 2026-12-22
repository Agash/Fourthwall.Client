// Corrects two defects in Fourthwall's published contract before Kiota generates the client.
//
// 1. A base schema that declares nothing cannot be generated, and adds nothing to the schemas that extend it. They
//    drop it.
// 2. Two paths that differ only in the name of a path parameter have the same signature, which OpenAPI forbids. Their
//    operations move under the first path, and take its parameter name.
//
// Usage: dotnet run scripts/patch-openapi.cs -- <input.json> <output.json>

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

JsonObject root = JsonNode.Parse(File.ReadAllText(args[0]))!.AsObject();

string[] shapes = ["type", "$ref", "oneOf", "anyOf", "allOf", "enum", "properties"];
JsonObject schemas = root["components"]!["schemas"]!.AsObject();
HashSet<string> empty = schemas
    .Where(s => s.Value is JsonObject definition && !shapes.Any(definition.ContainsKey))
    .Select(static s => "#/components/schemas/" + s.Key)
    .ToHashSet(StringComparer.Ordinal);
foreach ((string name, JsonNode? schema) in schemas)
{
    if (schema?["allOf"] is JsonArray parts)
    {
        int removed = parts.RemoveAll(part =>
            part?["$ref"]?.GetValue<string>() is string target && empty.Contains(target)
        );
        if (removed > 0)
        {
            Console.WriteLine($"Dropped the empty base of {name}");
        }
    }
}

Regex parameter = new(@"\{([^}]*)\}");
JsonObject paths = root["paths"]!.AsObject();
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
            return 1;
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

JsonSerializerOptions options = new()
{
    WriteIndented = true,
    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};
File.WriteAllText(args[1], root.ToJsonString(options) + "\n");
return 0;
