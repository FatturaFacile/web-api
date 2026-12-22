// <copyright file="ProcessEbillHubWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Handles <see cref="ProcessEbillHubWebhookCommand"/>. The address finds the biller (404 for an unknown or switched off one), the
/// signature is checked before anything is parsed (401), and every notification is saved on its own with its ledger row, so a replay is
/// a no-op. A notification of a type that moves the transmission goes through the lifecycle of Swiss eBill; "viewed" records that the
/// debtor opened the invoice and moves nothing.
/// </summary>
/// <param name="billers">The cross-tenant reader of the billers, found only by their unguessable slug.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="ledger">The deduplication ledger.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcessEbillHubWebhookCommandHandler(
    ICrossTenantReader<EbillBillerProfile> billers,
    IRepository<EbillTransmission> transmissions,
    IRepository<EbillWebhookEvent> ledger,
    EbillTransmissionLifecycle lifecycle,
    ISecretProtector secrets,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IOptions<SwissEbillOptions> options,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ProcessEbillHubWebhookCommand, EbillWebhookResultDto>
{
    /// <summary>The type of a notification that tells the debtor opened the invoice.</summary>
    public const string ViewedType = "viewed";

    private const int MaxEvents = 200;
    private const string DuplicateOutcome = "duplicate";

    /// <inheritdoc/>
    public Task<EbillWebhookResultDto> Handle(ProcessEbillHubWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BusinessRuleViolationException Unreadable(string message) => new(EbillErrors.PayloadUnreadable, message);

    private static bool IsViewed(JsonObject raw) =>
        EbillNotificationMapper.Pick(raw, "type", "eventType", "event_type", "status") is { } type
        && (string.Equals(type, ViewedType, StringComparison.OrdinalIgnoreCase) || string.Equals(type, "opened", StringComparison.OrdinalIgnoreCase));

    private static DateTime Moment(JsonObject raw, DateTime now) =>
        EbillNotificationMapper.Pick(raw, "occurred_at", "occurredAt", "timestamp") is { } text
        && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : now;

    private static List<HubEvent> Parse(ReadOnlyMemory<byte> body, DateTime now)
    {
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(body.Span, documentOptions: new JsonDocumentOptions { AllowDuplicateProperties = false });
        }
        catch (JsonException)
        {
            root = null;
        }

        if (root is not JsonObject envelope)
        {
            throw Unreadable("The webhook body is not an event.");
        }

        IReadOnlyList<JsonNode?> nodes = envelope["events"] is JsonArray list ? [.. list] : [envelope];
        if (nodes.Count is 0 or > MaxEvents)
        {
            throw Unreadable("The webhook body must carry between 1 and 200 events.");
        }

        return [.. nodes.Select(node => Read(node as JsonObject ?? throw Unreadable("The webhook body is not an event."), now))];
    }

    private static HubEvent Read(JsonObject raw, DateTime now)
    {
        if (IsViewed(raw))
        {
            var transaction = EbillNotificationMapper.Pick(raw, "six_transaction_id", "sixTransactionId", "transaction_id", "transactionId");
            var eventId = EbillNotificationMapper.Pick(raw, "event_id", "eventId", "id");
            return string.IsNullOrEmpty(transaction) || eventId is null || eventId.Length > EbillWebhookEvent.EventIdMaxLength
                ? throw Unreadable("The notification lacks its transaction or event id.")
                : new HubEvent(eventId, ViewedType, transaction, Moment(raw, now), raw, Notification: null);
        }

        var notification = EbillNotificationMapper.Map(raw, fallbackTransactionId: null, now);
        return notification is null || notification.EventId.Length > EbillWebhookEvent.EventIdMaxLength
            ? throw Unreadable("The notification has an unknown type or lacks its transaction or event id.")
            : new HubEvent(notification.EventId, notification.Type, notification.TransactionId, notification.OccurredAt, raw, notification);
    }

    private async Task<EbillWebhookResultDto> HandleCoreAsync(ProcessEbillHubWebhookCommand request, CancellationToken cancellationToken)
    {
        var biller = await FindBillerAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var secret = SdiSecrets.Reveal(secrets, biller.WebhookSecret);
        if (!EbillWebhookVerifier.IsHmacGenuine(secret, request.Call, clock.UtcNow, options.Value))
        {
            throw new UnauthenticatedException(EbillErrors.InvalidSignature, "The webhook signature is not valid.");
        }

        var events = Parse(request.Call.Body, clock.UtcNow);
        tenants.SetTenant(biller.TenantId);
        var outcomes = new List<EbillWebhookOutcomeDto>(events.Count);
        foreach (var received in events)
        {
            var outcome = await ApplyAsync(biller.Id, received, cancellationToken).ConfigureAwait(false);
            outcomes.Add(new EbillWebhookOutcomeDto(received.EventId, outcome));
        }

        return new EbillWebhookResultDto(outcomes);
    }

    private async Task<EbillBillerProfile> FindBillerAsync(string slug, CancellationToken cancellationToken)
    {
        var rows = await billers.ListAsync(b => b.WebhookSlug == slug, cancellationToken).ConfigureAwait(false);
        var found = rows.Count == 1 ? rows[0] : null;

        // The same answer for an unknown slug and a biller that is switched off: the endpoint reveals nothing.
        return found is { IsDeleted: false, Active: true, TenantId: not null }
            ? found
            : throw new EntityNotFoundException(EbillErrors.UnknownWebhook, "Unknown webhook endpoint.", parameters: null);
    }

    private async Task<string> ApplyAsync(Guid billerId, HubEvent received, CancellationToken cancellationToken)
    {
        var eventId = received.EventId;
        if (await ledger.AnyAsync(e => e.WebhookEventId == eventId, cancellationToken).ConfigureAwait(false))
        {
            return DuplicateOutcome;
        }

        var transaction = received.TransactionId;
        var matches = await transmissions.ListAsync(t => t.SixTransactionId == transaction && t.BillerProfileId == billerId, cancellationToken).ConfigureAwait(false);
        var transmission = (matches.Count == 0 ? null : await transmissions.GetByIdAsync(matches[0].Id, cancellationToken).ConfigureAwait(false))
            ?? throw new EntityNotFoundException(EbillErrors.UnknownTransaction, "No eBill of this biller carries this transaction id.", parameters: null);

        var text = received.Raw.ToJsonString();
        var entry = new EbillWebhookEvent(eventId, received.Type, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text))), clock.UtcNow);
        var outcome = received.Notification is { } notification
            ? await lifecycle.ApplyAsync(transmission, notification, cancellationToken).ConfigureAwait(false)
            : await ViewAsync(transmission, received, cancellationToken).ConfigureAwait(false);
        entry.Complete(transmission.Id, outcome, JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(text)!, clock.UtcNow);
        await ledger.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return outcome;
    }

    private async Task<string> ViewAsync(EbillTransmission transmission, HubEvent received, CancellationToken cancellationToken)
    {
        if (transmission.ViewedAt is not null)
        {
            return EbillTransmissionLifecycle.DuplicateState;
        }

        transmission.RecordViewed(received.At);
        var entry = transmission.Event(ViewedType, EbillEventSources.GatewayWebhook, received.At, transmission.Status, transmission.Status, EbillDetails.Of(("event_id", received.EventId), ("six_transaction_id", received.TransactionId)));
        await lifecycle.AppendAsync(entry, cancellationToken, received.EventId).ConfigureAwait(false);
        return EbillTransmissionLifecycle.Applied;
    }

    private sealed record HubEvent(string EventId, string Type, string TransactionId, DateTime At, JsonObject Raw, EbillNotification? Notification);
}
