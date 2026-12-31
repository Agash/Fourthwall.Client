using System.Text.Json.Serialization;
using Fourthwall.Client.Authentication;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Json;

/// <summary>How tokens and webhook deliveries are read, without reflection.</summary>
// Of a delivery only the envelope is read here; the payloads are generated models, which Kiota's parser reads from its data element.
// A repeated key fails: another reader of the same signed body could take the other value.
[JsonSerializable(typeof(FourthwallTokenAnswer))]
[JsonSerializable(typeof(FourthwallWebhookEnvelope))]
[JsonSourceGenerationOptions(
    AllowDuplicateProperties = false,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
internal sealed partial class FourthwallJsonSerializerContext : JsonSerializerContext;
