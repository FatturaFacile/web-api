// <copyright file="RunCrediting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Credits the invoices of a reversed run and mirrors the credit notes to the recipients.</summary>
/// <param name="repositories">The records.</param>
/// <param name="parties">The intercompany party links.</param>
/// <param name="notes">The credit note issuer.</param>
/// <param name="lines">The invoice lines.</param>
/// <param name="mirror">The intercompany mirroring.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunCrediting(
    RunInvoicingRepositories repositories,
    RunParties parties,
    CorrectiveNoteIssuer notes,
    InvoiceLineStore lines,
    IntercompanyMirrorService mirror,
    IUnitOfWork unitOfWork)
{
    /// <summary>Credits every issued invoice of a run. It runs inside the transaction of the caller.</summary>
    /// <param name="run">The run.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the credit notes are stored.</returns>
    public Task CreditAsync(TransferPricingRun run, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(reason);
        return CreditCoreAsync(run, reason, cancellationToken);
    }

    private async Task CreditCoreAsync(TransferPricingRun run, string reason, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        var rows = await repositories.RunInvoices.ListAsync(i => i.RunId == runId, cancellationToken).ConfigureAwait(false);

        // A true-down is itself a credit note: undoing it needs a debit note, so it is refused rather than left half reversed.
        if (rows.Any(i => i.CreditNoteId is not null))
        {
            throw TransferPricingErrors.RunNotEditable();
        }

        foreach (var row in rows.Where(i => string.Equals(i.Status, TransferPricingRunVocabulary.InvoiceIssued, StringComparison.Ordinal)).OrderBy(i => i.CreatedAt))
        {
            await CreditAsync(row.Id, reason, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CreditAsync(Guid rowId, string reason, CancellationToken cancellationToken)
    {
        var row = (await repositories.RunInvoices.GetByIdAsync(rowId, cancellationToken).ConfigureAwait(false))!;
        var agreement = await repositories.Agreements.GetByIdAsync(row.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw TransferPricingErrors.AgreementNotFound();
        var original = await repositories.Invoices.GetByIdAsync(row.ActiveInvoiceId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw TransferPricingErrors.NoInvoiceToCredit(agreement.ContractCode);
        var party = await parties.ForTransactionAsync(row.TransactionLinkId!.Value, original.ContactId, cancellationToken).ConfigureAwait(false);
        InvoiceLineInput[] items =
        [
            .. (await lines.ListAsync(original.Id, cancellationToken).ConfigureAwait(false))
                .Select(i => new InvoiceLineInput(i.ProductId, i.Description, i.Quantity, i.UnitPrice, i.TaxRate, i.DiscountPercentage)),
        ];
        var note = await notes.IssueAsync(
            new CorrectiveNoteRequest(original.Id, CorrectiveNoteKind.Credit, Date: null, DueDate: null, reason, items, original.VatNature),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await MirrorAsync(party, note, agreement.ContractCode, cancellationToken).ConfigureAwait(false);
        row.CreditNoteId = note.Id;
        row.Status = TransferPricingRunVocabulary.InvoiceCredited;
        repositories.RunInvoices.Update(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private Task<IntercompanyTransactionLink> MirrorAsync(IntercompanyPartyLink party, Invoice note, string contract, CancellationToken cancellationToken) =>
        parties.InGroupAsync(
            party,
            async group =>
            {
                var link = await mirror.MirrorIssuedAsync(group, party, note, cancellationToken).ConfigureAwait(false);
                if (string.Equals(link.Status, IntercompanyVocabulary.Drafted, StringComparison.Ordinal))
                {
                    await mirror.ConfirmAsync(link, cancellationToken).ConfigureAwait(false);
                }

                return string.Equals(link.Status, IntercompanyVocabulary.Failed, StringComparison.Ordinal)
                    ? throw TransferPricingErrors.MirrorFailed(contract)
                    : link;
            },
            cancellationToken);
}
