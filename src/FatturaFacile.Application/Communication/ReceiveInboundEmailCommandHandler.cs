// <copyright file="ReceiveInboundEmailCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ReceiveInboundEmailCommand"/>: the signature is the credential and names the company.</summary>
/// <param name="shared">The channel configurations of every company.</param>
/// <param name="settings">The configuration rules.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="replays">The accepted calls.</param>
/// <param name="validator">The body rules.</param>
/// <param name="rules">The inbox rules.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiveInboundEmailCommandHandler(
    ICrossTenantReader<CommunicationChannelSetting> shared,
    CommunicationChannelSettings settings,
    ITenantProvider tenants,
    IWebhookClaimStore replays,
    IValidator<InboundEmailPayload> validator,
    CommunicationConversations rules,
    TimeProvider clock) : IRequestHandler<ReceiveInboundEmailCommand, InboundEmailResult>
{
    /// <inheritdoc/>
    public Task<InboundEmailResult> Handle(ReceiveInboundEmailCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static InboundEmailPayload Parse(ReadOnlySpan<byte> body)
    {
        try
        {
            return JsonSerializer.Deserialize<InboundEmailPayload>(body) ?? throw CommunicationErrors.InvalidWebhookBody();
        }
        catch (JsonException)
        {
            throw CommunicationErrors.InvalidWebhookBody();
        }
    }

    private async Task<InboundEmailResult> HandleCoreAsync(ReceiveInboundEmailCommand request, CancellationToken cancellationToken)
    {
        var id = request.ChannelId;
        var found = await shared.ListAsync(
            c => c.Id == id && c.Channel == CommunicationChannelCodes.Email && c.IsEnabled && c.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var setting = found.Count == 0 ? null : found[0];
        var secret = setting?.TenantId is null ? null : settings.Credentials(setting).AsReadOnly().GetValueOrDefault(CommunicationCredentials.InboundSecret);
        if (string.IsNullOrEmpty(secret))
        {
            return new InboundEmailResult(InboundEmailOutcomes.UnknownChannel);
        }

        if (!InboundEmailSignature.IsValid(secret, request.Timestamp, request.Signature, request.Body.Span, clock.GetUtcNow()))
        {
            return new InboundEmailResult(InboundEmailOutcomes.InvalidSignature);
        }

        var payload = Parse(request.Body.Span);
        await validator.ValidateAndThrowAsync(payload, cancellationToken).ConfigureAwait(false);

        // The same signed call is taken once, so a captured or repeated delivery does not duplicate the message.
        var claim = "comm-email:" + id.ToString("N") + ":" + request.Signature!.ToLowerInvariant();
        if (!replays.TryClaim(claim, InboundEmailSignature.Tolerance * 2))
        {
            throw CommunicationErrors.WebhookReplayed();
        }

        var recorded = false;
        try
        {
            tenants.SetTenant(setting!.TenantId!.Value);
            var message = await rules.ReceiveAsync(
                new InboundMessageInput
                {
                    Channel = CommunicationChannelCodes.Email,
                    Address = payload.From,
                    Name = payload.FromName,
                    Subject = payload.Subject,
                    Body = payload.Text,
                    ReceivedAt = payload.ReceivedAt,
                },
                cancellationToken).ConfigureAwait(false);
            recorded = true;
            return new InboundEmailResult(InboundEmailOutcomes.Accepted, message);
        }
        finally
        {
            if (!recorded)
            {
                replays.Release(claim);
            }
        }
    }
}
