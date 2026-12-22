using System.Text.Json.Serialization;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Json;

// Only the envelope is read here; the payloads are generated models, which Kiota's parser reads from its data element.
// A repeated key fails: another reader of the same signed body could take the other value.
[JsonSerializable(typeof(FourthwallWebhookEnvelope))]
[JsonSourceGenerationOptions(
    AllowDuplicateProperties = false,
    PropertyNamingPolicy = JsonKnownNamingPolicy.Unspecified,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    WriteIndented = false
)]
internal sealed partial class FourthwallJsonSerializerContext : JsonSerializerContext;
