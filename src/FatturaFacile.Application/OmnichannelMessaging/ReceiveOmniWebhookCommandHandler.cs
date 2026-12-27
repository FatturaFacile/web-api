// <copyright file="ReceiveOmniWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ReceiveOmniWebhookCommand"/>: verifies, applies once, then runs what was asked for.</summary>
/// <param name="shared">The accounts of every company.</param>
/// <param name="accounts">The accounts of the company.</param>
/// <param name="receipts">The callbacks already applied.</param>
/// <param name="rules">The account rules.</param>
/// <param name="inbox">The incoming events.</param>
/// <param name="buttons">The button actions.</param>
/// <param name="fallback">The SMS fallback.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveOmniWebhookCommandHandler(
    ICrossTenantReader<OmniMessagingAccount> shared,
    IRepository<OmniMessagingAccount> accounts,
    IRepository<OmniWebhookReceipt> receipts,
    OmniAccounts rules,
    OmniInbox inbox,
    OmniButtonActions buttons,
    OmniFallback fallback,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveOmniWebhookCommand, OmniWebhookResult>
{
    /// <inheritdoc/>
    public Task<OmniWebhookResult> Handle(ReceiveOmniWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniWebhookResult> HandleCoreAsync(ReceiveOmniWebhookCommand request, CancellationToken cancellationToken)
    {
        var id = request.AccountId;
        var found = (await shared.ListAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is not { IsDeleted: false, IsActive: true, TenantId: { } tenantId }
            || !string.Equals(OmniChannelTypes.Family(found.ChannelType), request.Channel, StringComparison.Ordinal))
        {
            return new OmniWebhookResult(OmniWebhookOutcomes.UnknownAccount);
        }

        var secret = string.Equals(found.ChannelType, OmniChannelTypes.SmsTwilio, StringComparison.Ordinal)
            ? rules.Credentials(found).GetValueOrDefault(OmniCredentialKeys.AuthToken)
            : rules.WebhookSecret(found);
        if (!OmniWebhookSignature.IsValid(found.ChannelType, secret, request.Call, clock.UtcNow))
        {
            return new OmniWebhookResult(OmniWebhookOutcomes.InvalidSignature);
        }

        tenants.SetTenant(tenantId);
        var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw OmniErrors.AccountNotFound();
        var events = OmniWebhookParser.Parse(account.ChannelType, request.Call.Body.Span);
        var fingerprint = Convert.ToHexStringLower(SHA256.HashData(request.Call.Body.Span));
        var batch = await ApplyAsync(account, fingerprint, events, cancellationToken).ConfigureAwait(false);
        foreach (var followUp in batch.FollowUps)
        {
            if (followUp.FailedMessageId is { } failed)
            {
                _ = await fallback.EvaluateAsync(failed, request.Call.PublicBase, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await buttons.RunAsync(followUp.ThreadId!.Value, followUp.ButtonId!, account.Id, request.Call.PublicBase, cancellationToken).ConfigureAwait(false);
            }
        }

        return new OmniWebhookResult(OmniWebhookOutcomes.Accepted, batch.Processed, batch.Duplicate);
    }

    private async Task<OmniInboxBatch> ApplyAsync(OmniMessagingAccount account, string fingerprint, IReadOnlyList<OmniInboundEvent> events, CancellationToken cancellationToken)
    {
        var accountId = account.Id;
        var duplicate = await receipts.AnyAsync(r => r.AccountId == accountId && r.Fingerprint == fingerprint, cancellationToken).ConfigureAwait(false);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            if (!duplicate)
            {
                // The unique index stops two concurrent deliveries of one body: the loser fails and the provider sends it again.
                await receipts.AddAsync(new OmniWebhookReceipt { AccountId = accountId, Fingerprint = fingerprint }, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            var batch = await inbox.ApplyAsync(account, events, duplicate, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return batch;
        }
    }
}
