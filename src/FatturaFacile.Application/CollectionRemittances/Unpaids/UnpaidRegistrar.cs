// <copyright file="UnpaidRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Application.CollectionRemittances.Remittances;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>
/// Registers one unpaid: the entry, the reopened receivable, the debit note of the expenses, the rating of the customer, the mandate and the
/// status of the remittance.
/// </summary>
/// <param name="items">The receivables.</param>
/// <param name="batches">The remittances.</param>
/// <param name="installments">The installments.</param>
/// <param name="reopened">The reopened receivables.</param>
/// <param name="notes">The debit notes.</param>
/// <param name="returns">The returns.</param>
/// <param name="ratings">The ratings.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="drawing">The credit lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class UnpaidRegistrar(
    IRepository<CollectionRemittanceItem> items,
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<InvoiceInstallment> installments,
    IRepository<ReopenedInstallment> reopened,
    IRepository<PenaltyDebitNote> notes,
    IRepository<UnpaidReturn> returns,
    IRepository<CustomerCollectionRating> ratings,
    IRepository<DirectDebitMandate> mandates,
    RemittanceLedger ledger,
    CreditLineDrawing drawing,
    IUnitOfWork unitOfWork,
    TimeProvider time)
{
    /// <summary>Registers an unpaid and saves it.</summary>
    /// <param name="item">The receivable.</param>
    /// <param name="batch">Its remittance.</param>
    /// <param name="parsed">The return, with its day.</param>
    /// <param name="penalty">The expenses to charge again.</param>
    /// <param name="channel">How it arrived.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    public Task<UnpaidReturn> RegisterAsync(CollectionRemittanceItem item, CollectionRemittanceBatch batch, ParsedReturn parsed, decimal penalty, string channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(parsed);
        return RegisterCoreAsync(item, batch, parsed, penalty, channel, cancellationToken);
    }

    private async Task<UnpaidReturn> RegisterCoreAsync(CollectionRemittanceItem item, CollectionRemittanceBatch batch, ParsedReturn parsed, decimal penalty, string channel, CancellationToken cancellationToken)
    {
        var date = parsed.ReturnDate ?? DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var afterSettlement = string.Equals(item.Status, CollectionItemStatuses.Collected, StringComparison.Ordinal);
        var installment = await installments.GetByIdAsync(item.InstallmentId, cancellationToken).ConfigureAwait(false);
        var invoiceId = installment?.InvoiceId ?? Guid.Empty;
        var entry = await ledger.ReturnAsync(batch, item, parsed.BankCharges, date, cancellationToken).ConfigureAwait(false);
        item.Status = CollectionItemStatuses.UnpaidReturned;
        items.Update(item);
        if (!afterSettlement)
        {
            await drawing.ReleaseAsync(batch.BankCreditLineId, item.AdvanceAmount, cancellationToken).ConfigureAwait(false);
        }

        var receivable = new ReopenedInstallment(item.InstallmentId, invoiceId, item.CustomerId, date, item.Amount);
        await reopened.AddAsync(receivable, cancellationToken).ConfigureAwait(false);
        PenaltyDebitNote? note = null;
        if (penalty > 0m)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"ND-{date.Year}-");
            var issued = await notes.ListAsync(n => n.NoteNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
            note = new PenaltyDebitNote(item.CustomerId, prefix + (issued.Count + 1).ToString("000000", CultureInfo.InvariantCulture), date, batch.Currency, penalty);
            note.Describe(invoiceId, "Unpaid return charges " + parsed.ReasonCode);
            await notes.AddAsync(note, cancellationToken).ConfigureAwait(false);
        }

        var unpaid = new UnpaidReturn
        {
            BatchId = batch.Id,
            ItemId = item.Id,
            OriginalInstallmentId = item.InstallmentId,
            CustomerId = item.CustomerId,
            ReturnType = parsed.ReturnType,
            RTransaction = parsed.RTransaction,
            ReasonCode = parsed.ReasonCode,
            ReasonSource = parsed.ReasonSource,
            ReturnDate = date,
            OriginalAmount = item.Amount,
            BankCharges = parsed.BankCharges,
            PenaltyRebill = penalty,
            ReopenedInstallmentId = receivable.Id,
            PenaltyDebitNoteId = note?.Id,
            JournalEntryId = entry,
            InputChannel = channel,
        };
        await returns.AddAsync(unpaid, cancellationToken).ConfigureAwait(false);
        await RateAsync(item, parsed.ReasonCode, date, cancellationToken).ConfigureAwait(false);
        await CloseMandateAsync(item, parsed, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var id = batch.Id;
        batch.Status = BatchClosing.StatusOf(batch.Status, await items.ListAsync(i => i.BatchId == id, cancellationToken).ConfigureAwait(false));
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return unpaid;
    }

    private async Task RateAsync(CollectionRemittanceItem item, string reason, DateOnly date, CancellationToken cancellationToken)
    {
        var customer = item.CustomerId;
        var found = await ratings.ListAsync(r => r.CustomerId == customer, cancellationToken).ConfigureAwait(false);
        var rating = found.Count > 0 ? found[0] : new CustomerCollectionRating { CustomerId = customer };
        rating.RecordUnpaid(item.Amount, ReturnReasonCatalog.IsCustomerFault(reason), date);
        if (found.Count > 0)
        {
            ratings.Update(rating);
        }
        else
        {
            await ratings.AddAsync(rating, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CloseMandateAsync(CollectionRemittanceItem item, ParsedReturn parsed, CancellationToken cancellationToken)
    {
        var mandate = item.MandateId is { } id ? await mandates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (mandate is null)
        {
            return;
        }

        if (string.Equals(parsed.RTransaction, "REVOCATION", StringComparison.Ordinal))
        {
            mandate.Status = MandateStatuses.Revoked;
            mandate.RevokedAt = time.GetUtcNow().UtcDateTime;
            mandate.RevocationReason = "R-transaction " + parsed.ReasonCode;
            mandates.Update(mandate);
        }
        else if (string.Equals(parsed.ReasonCode, "MD01", StringComparison.Ordinal) && string.Equals(mandate.Status, MandateStatuses.Active, StringComparison.Ordinal))
        {
            mandate.Status = MandateStatuses.Suspended;
            mandates.Update(mandate);
        }
    }
}
