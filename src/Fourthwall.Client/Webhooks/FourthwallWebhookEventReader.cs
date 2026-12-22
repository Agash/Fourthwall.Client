using System.Collections.Frozen;
using System.Text.Json;
using Fourthwall.Client.Events;
using Fourthwall.Client.Generated.Models.Openapi.Model;
using Fourthwall.Client.Generated.Models.Openapi.Model.CartAbandonedV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.DonationV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.GiftDraftV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.GiftPurchaseV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.MembershipSupporterV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.OfferAbstractV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.OrderUpdatedV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.OrderV1;
using Fourthwall.Client.Generated.Models.Openapi.Model.Promotions;
using Fourthwall.Client.Models;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;

namespace Fourthwall.Client.Webhooks;

/// <summary>Turns a delivery into the event of its type, with the payload in its generated model.</summary>
internal static class FourthwallWebhookEventReader
{
    private static readonly FrozenDictionary<
        string,
        Func<FourthwallWebhookEnvelope, FourthwallWebhookEvent?>
    > _readers = new Dictionary<string, Func<FourthwallWebhookEnvelope, FourthwallWebhookEvent?>>(
        StringComparer.Ordinal
    )
    {
        [FourthwallWebhookEventType.OrderPlaced] = Read(
            OrderV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallOrderPlacedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.OrderUpdated] = Read(
            OrderUpdatedV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallOrderUpdatedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.Donation] = Read(
            DonationV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallDonationWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.SubscriptionPurchased] = Read(
            MembershipSupporterV1.CreateFromDiscriminatorValue,
            static (envelope, data) =>
                new FourthwallSubscriptionPurchasedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.SubscriptionExpired] = Read(
            MembershipSupporterV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallSubscriptionExpiredWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.SubscriptionChanged] = Read(
            MembershipSupporterV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallSubscriptionChangedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.GiftPurchase] = Read(
            GiftPurchaseV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallGiftPurchaseWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.GiftDrawStarted] = Read(
            GiftDraftV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallGiftDrawStartedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.GiftDrawEnded] = Read(
            GiftDraftV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallGiftDrawEndedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.ProductCreated] = Read(
            OfferFullV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallProductCreatedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.ProductUpdated] = Read(
            OfferUpdatedV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallProductUpdatedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.CollectionUpdated] = Read(
            CollectionV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallCollectionUpdatedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.PromotionCreated] = Read(
            PromotionV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallPromotionCreatedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.PromotionUpdated] = Read(
            PromotionV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallPromotionUpdatedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.PromotionStatusChanged] = Read(
            PromotionV1.CreateFromDiscriminatorValue,
            static (envelope, data) =>
                new FourthwallPromotionStatusChangedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.NewsletterSubscribed] = Read(
            NewsletterSubscribedV1.CreateFromDiscriminatorValue,
            static (envelope, data) =>
                new FourthwallNewsletterSubscribedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.ThankYouSent] = Read(
            ThankYouV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallThankYouSentWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.PlatformAppDisconnected] = Read(
            PlatformAppDisconnectedV1.CreateFromDiscriminatorValue,
            static (envelope, data) =>
                new FourthwallPlatformAppDisconnectedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.CartAbandoned1H] = Read(
            CartAbandonedV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallCartAbandonedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.CartAbandoned24H] = Read(
            CartAbandonedV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallCartAbandonedWebhookEvent(envelope, data)
        ),
        [FourthwallWebhookEventType.CartAbandoned72H] = Read(
            CartAbandonedV1.CreateFromDiscriminatorValue,
            static (envelope, data) => new FourthwallCartAbandonedWebhookEvent(envelope, data)
        ),
    }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>
    /// Reads the event of a delivery: an unknown event for a type without a reader, and <see langword="null"/> for a
    /// delivery without a payload.
    /// </summary>
    /// <exception cref="JsonException">The payload does not have the shape of its type.</exception>
    /// <exception cref="InvalidOperationException">A value in the payload has another JSON type.</exception>
    /// <exception cref="FormatException">A date or identifier in the payload is malformed.</exception>
    public static FourthwallWebhookEvent? Read(FourthwallWebhookEnvelope envelope) =>
        _readers.TryGetValue(
            envelope.Type,
            out Func<FourthwallWebhookEnvelope, FourthwallWebhookEvent?>? read
        )
            ? read(envelope)
            : new FourthwallUnknownWebhookEvent(envelope);

    private static Func<FourthwallWebhookEnvelope, FourthwallWebhookEvent?> Read<TData>(
        ParsableFactory<TData> factory,
        Func<FourthwallWebhookEnvelope, TData, FourthwallWebhookEvent> create
    )
        where TData : class, IParsable =>
        envelope =>
            envelope.Data.ValueKind == JsonValueKind.Object
            && new JsonParseNode(envelope.Data).GetObjectValue(factory) is TData data
                ? create(envelope, data)
                : null;
}
