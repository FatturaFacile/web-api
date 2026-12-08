// <copyright file="ProcessEbillWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// Handles <see cref="ProcessEbillWebhookCommand"/>. The signature is checked before anything is parsed. Every
/// notification is saved on its own together with its ledger row, so a replay is a no-op and a failure leaves no trace.
/// </summary>
/// <param name="issuers">The cross-tenant reader of the addressed issuer, found only by its unguessable slug.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="ledger">The deduplication ledger.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcessEbillWebhookCommandHandler(
    ICrossTenantReader<EbillSetting> issuers,
    IRepository<EbillTransmission> transmissions,
    IRepository<EbillWebhookEvent> ledger,
    EbillTransmissionLifecycle lifecycle,
    ISecretProtector secrets,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IOptions<SwissEbillOptions> options,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ProcessEbillWebhookCommand, EbillWebhookResultDto>
{
    /// <summary>The outcome of a replayed notification.</summary>
    public const string Duplicate = "duplicate";

    private const int MaxEvents = 200;

    /// <inheritdoc />
    public Task<EbillWebhookResultDto> Handle(ProcessEbillWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<(EbillNotification Notification, JsonObject Raw)> Parse(ReadOnlyMemory<byte> body, DateTime now)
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

        var parsed = new List<(EbillNotification Notification, JsonObject Raw)>(nodes.Count);
        foreach (var node in nodes)
        {
            var raw = node as JsonObject ?? throw Unreadable("The webhook body is not an event.");
            var notification = EbillNotificationMapper.Map(raw, fallbackTransactionId: null, now);
            if (notification is null || notification.EventId.Length > EbillWebhookEvent.EventIdMaxLength)
            {
                throw Unreadable("The notification has an unknown type or lacks its transaction or event id.");
            }

            parsed.Add((notification, raw));
        }

        return parsed;
    }

    private static BusinessRuleViolationException Unreadable(string message) => new(EbillErrors.PayloadUnreadable, message);

    private async Task<EbillWebhookResultDto> HandleCoreAsync(ProcessEbillWebhookCommand request, CancellationToken cancellationToken)
    {
        var setting = await FindIssuerAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var secret = SdiSecrets.Reveal(secrets, setting.WebhookSecret);
        if (!EbillWebhookVerifier.IsGenuine(setting, secret, request.Call, clock.UtcNow, options.Value))
        {
            throw new UnauthenticatedException(EbillErrors.InvalidSignature, "The webhook signature is not valid.");
        }

        var events = Parse(request.Call.Body, clock.UtcNow);
        tenants.SetTenant(setting.TenantId);
        var outcomes = new List<EbillWebhookOutcomeDto>(events.Count);
        foreach (var (notification, raw) in events)
        {
            var outcome = await ApplyAsync(notification, raw, cancellationToken).ConfigureAwait(false);
            outcomes.Add(new EbillWebhookOutcomeDto(notification.EventId, outcome));
        }

        return new EbillWebhookResultDto(outcomes);
    }

    private async Task<EbillSetting> FindIssuerAsync(string slug, CancellationToken cancellationToken)
    {
        var rows = await issuers.ListAsync(s => s.WebhookSlug == slug, cancellationToken).ConfigureAwait(false);
        var found = rows.Count == 1 ? rows[0] : null;

        // The same answer for an unknown slug and a disabled company: the endpoint reveals nothing.
        return found is { IsDeleted: false, EbillEnabled: true, TenantId: not null }
            ? found
            : throw new EntityNotFoundException(EbillErrors.UnknownWebhook, "Unknown webhook endpoint.", parameters: null);
    }

    private async Task<string> ApplyAsync(EbillNotification notification, JsonObject raw, CancellationToken cancellationToken)
    {
        var eventId = notification.EventId;
        if (await ledger.AnyAsync(e => e.WebhookEventId == eventId, cancellationToken).ConfigureAwait(false))
        {
            return Duplicate;
        }

        var transaction = notification.TransactionId;
        var matches = await transmissions.ListAsync(t => t.SixTransactionId == transaction, cancellationToken).ConfigureAwait(false);
        var transmission = (matches.Count == 0 ? null : await transmissions.GetByIdAsync(matches[0].Id, cancellationToken).ConfigureAwait(false))
            ?? throw new EntityNotFoundException(EbillErrors.UnknownTransaction, "No eBill carries this transaction id.", parameters: null);

        var text = raw.ToJsonString();
        var entry = new EbillWebhookEvent(eventId, notification.Type, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text))), clock.UtcNow);
        var outcome = await lifecycle.ApplyAsync(transmission, notification, cancellationToken).ConfigureAwait(false);
        entry.Complete(transmission.Id, outcome, JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(text)!, clock.UtcNow);
        await ledger.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return outcome;
    }
}
