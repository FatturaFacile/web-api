// <copyright file="SyncAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="SyncAccountCommand"/>.
/// </summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="connector">The connector.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="ingestor">The ingestion.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncAccountCommandHandler(
    IRepository<CertifiedMailAccount> accounts,
    ICertifiedMailConnector connector,
    ISecretProtector secrets,
    EnvelopeIngestor ingestor,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncAccountCommand, SyncSummaryDto>
{
    /// <inheritdoc/>
    public Task<SyncSummaryDto> Handle(SyncAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SyncSummaryDto> HandleCoreAsync(SyncAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.AccountNotFound();
        MailboxFetch fetch;
#pragma warning disable CA1031 // Any connector failure is reported on the mailbox.
        try
        {
            fetch = await connector.FetchAsync(MailboxSettingsFactory.Create(account, secrets), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            var key = exception is CertifiedMailConnectionException ? exception.Message : "connection_unreachable";
            account.ConnectionStatus = CertifiedMailVocabulary.ConnectionFailed;
            account.LastError = key;
            account.LastSyncAt = clock.UtcNow;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new SyncSummaryDto(0, 0, 0, [key]);
        }

        var (fetched, created, attached) = (0, 0, 0);
        long? stoppedAt = null;
        var completed = true;
        foreach (var item in fetch.Messages)
        {
            fetched++;
            try
            {
                var outcome = await ingestor.IngestAsync(account, item, cancellationToken).ConfigureAwait(false);
                created += outcome == IngestOutcome.Created ? 1 : 0;
                attached += outcome == IngestOutcome.Receipt ? 1 : 0;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // The sync stops here and the cursor stays before the item, so the act is retried instead of skipped.
                unitOfWork.DiscardChanges();
                completed = false;
                stoppedAt = item.Uid;
                break;
            }
        }
#pragma warning restore CA1031

        account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.AccountNotFound();
        var cursor = completed ? fetch.LastUid : Math.Max(0, (stoppedAt ?? 1) - 1);
        account.LastUid = cursor > 0 || fetch.UidValidity is not null ? cursor : account.LastUid;
        account.UidValidity = fetch.UidValidity ?? account.UidValidity;
        account.ApiWatermark = completed ? fetch.Watermark ?? account.ApiWatermark : account.ApiWatermark;
        account.LastSyncAt = clock.UtcNow;
        account.ConnectionStatus = completed ? CertifiedMailVocabulary.ConnectionOk : CertifiedMailVocabulary.ConnectionFailed;
        account.LastError = completed ? null : "ingest_failed";
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SyncSummaryDto(fetched, created, attached, completed ? [] : ["ingest_failed"]);
    }
}
