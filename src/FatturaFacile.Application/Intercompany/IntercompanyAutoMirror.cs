// <copyright file="IntercompanyAutoMirror.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The hooks of the mirror engine into invoicing. A posted invoice, debit note or credit note issued to a contact that stands
/// for another entity of a group is mirrored when the group has auto mirroring on; a settled invoice carries its payment to
/// the mirror when payment sync is on. A failure never breaks the posting: it is logged and the document is picked up again by
/// the scan or by a manual retry.
/// </summary>
/// <param name="readers">The records the hooks read.</param>
/// <param name="mirror">The mirroring.</param>
/// <param name="payments">The payment sync.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class IntercompanyAutoMirror(
    IntercompanyHookReaders readers,
    IntercompanyMirrorService mirror,
    IntercompanyPaymentSync payments,
    MemberTenantScope tenantScope,
    IUnitOfWork unitOfWork,
    ILogger<IntercompanyAutoMirror> logger)
{
    /// <summary>Handles the signals of a command.</summary>
    /// <param name="signals">The signals.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when every signal was handled.</returns>
    public Task ProcessAsync(IReadOnlyList<IntercompanyDocumentSignal> signals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(signals);
        return ProcessCoreAsync(signals, cancellationToken);
    }

    [LoggerMessage(EventId = 7901, Level = LogLevel.Warning, Message = "The intercompany hook of document {InvoiceId} of tenant {TenantId} failed")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid invoiceId, Guid tenantId);

    private async Task ProcessCoreAsync(IReadOnlyList<IntercompanyDocumentSignal> signals, CancellationToken cancellationToken)
    {
        foreach (var signal in signals)
        {
            try
            {
                await (signal.IsPayment ? PaidAsync(signal, cancellationToken) : PostedAsync(signal, cancellationToken)).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                unitOfWork.DiscardChanges();
                LogFailure(logger, exception, signal.InvoiceId, signal.TenantId);
            }
        }
    }

    private async Task PostedAsync(IntercompanyDocumentSignal signal, CancellationToken cancellationToken)
    {
        var invoice = await tenantScope.RunAsAsync(signal.TenantId, async () =>
            (await readers.Invoices.ListAsync(i => i.Id == signal.InvoiceId && i.Status == InvoiceStatuses.Posted, cancellationToken).ConfigureAwait(false)).FirstOrDefault()).ConfigureAwait(false);
        if (invoice?.IsProforma != false)
        {
            return;
        }

        var party = (await readers.PartyLinks.ListAsync(
            p => p.EntityTenantId == signal.TenantId && p.ContactId == invoice.ContactId && p.Role == IntercompanyVocabulary.Customer,
            cancellationToken).ConfigureAwait(false)).OrderBy(p => p.CreatedAt).FirstOrDefault();
        if (party?.TenantId is not { } owner)
        {
            return;
        }

        _ = await tenantScope.RunAsAsync(owner, () => MirrorAsync(party, invoice, cancellationToken)).ConfigureAwait(false);
    }

    private async Task<bool> MirrorAsync(IntercompanyPartyLink party, Invoice invoice, CancellationToken cancellationToken)
    {
        var group = await readers.Groups.GetByIdAsync(party.GroupId, cancellationToken).ConfigureAwait(false);
        if (group is null)
        {
            return false;
        }

        var entities = await readers.Scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        if (!entities.Contains(party.EntityTenantId) || !entities.Contains(party.CounterpartyTenantId))
        {
            return false;
        }

        if (!(await readers.Settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false)).AutoMirror)
        {
            return false;
        }

        _ = await mirror.MirrorIssuedAsync(group, party, invoice, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task PaidAsync(IntercompanyDocumentSignal signal, CancellationToken cancellationToken)
    {
        var found = await readers.Links.ListAsync(l => l.SourceTenantId == signal.TenantId && l.SourceDocumentId == signal.InvoiceId, cancellationToken).ConfigureAwait(false);
        foreach (var candidate in found.Where(l => l.MirrorDocumentId is not null && (string.Equals(l.Status, IntercompanyVocabulary.Drafted, StringComparison.Ordinal) || string.Equals(l.Status, IntercompanyVocabulary.Confirmed, StringComparison.Ordinal))))
        {
            _ = await tenantScope.RunAsAsync(candidate.TenantId!.Value, () => CarryAsync(candidate, cancellationToken)).ConfigureAwait(false);
        }
    }

    private async Task<bool> CarryAsync(IntercompanyTransactionLink candidate, CancellationToken cancellationToken)
    {
        var group = await readers.Groups.GetByIdAsync(candidate.GroupId, cancellationToken).ConfigureAwait(false);
        var link = await readers.TrackedLinks.GetByIdAsync(candidate.Id, cancellationToken).ConfigureAwait(false);
        if (group is null || link is null)
        {
            return false;
        }

        await payments.SyncAsync(group, link, enforceSetting: true, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
