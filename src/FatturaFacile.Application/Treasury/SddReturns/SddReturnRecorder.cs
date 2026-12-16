// <copyright file="SddReturnRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>
/// Records the return of a direct debit (R-transaction, Laravel "SddReturnProcessor"). For every one: the collection entry of the ledger
/// is reversed and the payment allocation of the receivable is reversed, so the receivable is open again; the bank fee of the return is
/// booked to the bank charges; the mandate is revoked or suspended when the reason code says the authorisation or the account is no
/// longer usable. Callers run it inside a transaction and save the changes.
/// </summary>
/// <param name="items">The debits.</param>
/// <param name="batches">The batches.</param>
/// <param name="events">The returns.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="settlements">The allocations of the receivables.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="mandateStore">The consent log of the mandates.</param>
/// <param name="reconciler">The receivable reconciler.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="ledgerAccounts">The ledger accounts of the treasury.</param>
/// <param name="translator">The translations.</param>
/// <param name="actor">The signed-in user and the clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A return touches the debit, the mandate, the receivable, the ledger and the bank account together.")]
public sealed class SddReturnRecorder(
    IRepository<SddCollectionItem> items,
    IRepository<SddCollectionBatch> batches,
    IRepository<SddReturnEvent> events,
    IRepository<SddMandate> mandates,
    IRepository<ReceivableSettlement> settlements,
    IRepository<BankAccount> bankAccounts,
    SddMandateStore mandateStore,
    ReceivableReconciler reconciler,
    LedgerSourcePoster ledger,
    TreasuryLedgerAccounts ledgerAccounts,
    ITranslator translator,
    ClosingActor actor)
{
    private const string Currency = "EUR";

    /// <summary>Records the return of a debit; a debit returned before answers its event.</summary>
    /// <param name="item">The debit.</param>
    /// <param name="reasonCode">The ISO 20022 reason code.</param>
    /// <param name="description">The description of the bank, if any.</param>
    /// <param name="fee">The fee of the bank, zero for none.</param>
    /// <param name="date">The value date of the return.</param>
    /// <param name="fileName">The file the return was read from, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The debit was returned, or the ledger refuses a posting.</exception>
    public Task<SddReturnEvent> RecordAsync(SddCollectionItem item, string reasonCode, string? description, decimal fee, DateOnly date, string? fileName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentException.ThrowIfNullOrWhiteSpace(reasonCode);
        return RecordCoreAsync(item, reasonCode, description, fee, date, fileName, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = Currency, Description = description };

    private async Task<string> TextAsync(string key, string fallback, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<Guid?> ReverseCollectionAsync(SddCollectionItem item, BankAccount account, string code, DateOnly date, CancellationToken cancellationToken)
    {
        Guid? journalId = null;
        var entry = await ledger.FindAsync(SettleSddBatchCommandHandler.Source, item.Id, cancellationToken).ConfigureAwait(false);
        if (entry is { IsPosted: true })
        {
            var reason = await TextAsync(
                "treasury.sdd.return_posting",
                $"Reversal of SDD collection {item.EndToEndId} (reason {code})",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["reference"] = item.EndToEndId, ["code"] = code },
                cancellationToken).ConfigureAwait(false);
            journalId = (await ledger.ReverseAsync(entry.Id, date, reason, cancellationToken).ConfigureAwait(false)).Entry.Id;
        }

        var reference = item.EndToEndId;
        var receivable = item.ReceivableItemId;
        var allocation = (await settlements.ListAsync(s => s.ReceivableItemId == receivable && s.SourceReference == reference && s.ReversedAt == null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (allocation is not null)
        {
            _ = await reconciler.ReverseAsync(allocation.Id, actor.Id, cancellationToken).ConfigureAwait(false);
        }

        account.ApplyMovement(-item.Amount);
        return journalId;
    }

    private async Task BookFeeAsync(SddCollectionBatch batch, SddCollectionItem item, BankAccount account, decimal fee, DateOnly date, CancellationToken cancellationToken)
    {
        var expense = await ledgerAccounts.ForChargeAsync(TreasuryMovementTypes.BankFee, cancellationToken).ConfigureAwait(false);
        var bank = TreasuryLedgerAccounts.BankOf(account, "bank_account_id");
        var description = await TextAsync(
            "treasury.sdd.return_fee_posting",
            $"SDD return fees {item.EndToEndId}",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reference"] = item.EndToEndId },
            cancellationToken).ConfigureAwait(false);
        _ = await ledger.PostAsync(
            new SourcePosting(
                JournalTypes.SddReturnFeeSource,
                item.Id,
                date,
                description,
                [Line(expense, fee, 0m, description), Line(bank, 0m, fee, description)],
                batch.BatchReference,
                SourcePosting.NewEntryNumber("BNK")),
            cancellationToken).ConfigureAwait(false);
        account.ApplyMovement(-fee);
    }

    private async Task ApplyMandateActionAsync(SddMandate mandate, string? action, string code, CancellationToken cancellationToken)
    {
        var inForce = string.Equals(mandate.Status, SddMandateStatuses.Active, StringComparison.Ordinal) || string.Equals(mandate.Status, SddMandateStatuses.Suspended, StringComparison.Ordinal);
        if (action is null || !inForce)
        {
            return;
        }

        var reason = $"R-transaction {code}";
        if (string.Equals(action, SddReturnRules.Revoke, StringComparison.Ordinal))
        {
            mandate.Status = SddMandateStatuses.Revoked;
            mandate.RevokedAt = actor.UtcNow;
            mandate.RevocationReason = reason;
            await mandateStore.LogAsync(mandate, SddMandateEventTypes.Revoked, new { reason }, cancellationToken).ConfigureAwait(false);
        }
        else if (string.Equals(mandate.Status, SddMandateStatuses.Active, StringComparison.Ordinal))
        {
            mandate.Status = SddMandateStatuses.Suspended;
            mandate.SuspendedAt = actor.UtcNow;
            await mandateStore.LogAsync(mandate, SddMandateEventTypes.Suspended, new { reason }, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task RefreshBatchAsync(SddCollectionBatch batch, CancellationToken cancellationToken)
    {
        var batchId = batch.Id;
        var all = await items.ListAsync(i => i.BatchId == batchId, cancellationToken).ConfigureAwait(false);
        var returned = all.Count(i => string.Equals(i.Status, SddCollectionItemStatuses.Returned, StringComparison.Ordinal));
        if (returned == 0 || string.Equals(batch.Status, SddBatchStatuses.Cancelled, StringComparison.Ordinal))
        {
            return;
        }

        batch.Status = returned == all.Count ? SddBatchStatuses.Returned : SddBatchStatuses.PartiallyReturned;
        batches.Update(batch);
    }

    private async Task<SddReturnEvent> RecordCoreAsync(SddCollectionItem item, string reasonCode, string? description, decimal fee, DateOnly date, string? fileName, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var existing = (await events.ListAsync(e => e.CollectionItemId == itemId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return existing;
        }

        if (string.Equals(item.Status, SddCollectionItemStatuses.Returned, StringComparison.Ordinal))
        {
            throw SddReturnErrors.ItemReturned();
        }

        var code = reasonCode.Trim().ToUpperInvariant();
        var batch = await batches.GetByIdAsync(item.BatchId, cancellationToken).ConfigureAwait(false) ?? throw SddCollectionErrors.BatchNotFound();
        var account = await bankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false) ?? throw TreasuryErrors.BankAccountNotFound();
        var fee2 = Math.Round(fee, 2, MidpointRounding.AwayFromZero);
        Guid? journalId = null;
        if (string.Equals(item.Status, SddCollectionItemStatuses.Collected, StringComparison.Ordinal))
        {
            journalId = await ReverseCollectionAsync(item, account, code, date, cancellationToken).ConfigureAwait(false);
        }

        if (fee2 > 0m)
        {
            await BookFeeAsync(batch, item, account, fee2, date, cancellationToken).ConfigureAwait(false);
        }

        bankAccounts.Update(account);
        var action = SddReturnRules.MandateActionOf(code);
        var mandate = await mandates.GetByIdAsync(item.MandateId, cancellationToken).ConfigureAwait(false);
        if (mandate is not null)
        {
            await mandateStore.LogAsync(mandate, SddMandateEventTypes.Returned, new { code, item = item.EndToEndId, action }, cancellationToken).ConfigureAwait(false);
            await ApplyMandateActionAsync(mandate, action, code, cancellationToken).ConfigureAwait(false);
            mandates.Update(mandate);
        }

        item.Status = SddCollectionItemStatuses.Returned;
        item.ReturnReasonCode = code;
        item.ReturnedAt = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        items.Update(item);
        await RefreshBatchAsync(batch, cancellationToken).ConfigureAwait(false);

        var reasonText = string.IsNullOrWhiteSpace(description)
            ? await TextAsync($"treasury.sdd.reason.{code}", code, parameters: null, cancellationToken).ConfigureAwait(false)
            : description.Trim();
        var row = new SddReturnEvent
        {
            CollectionItemId = item.Id,
            MandateId = item.MandateId,
            ReceivableItemId = item.ReceivableItemId,
            ReasonCode = code,
            ReasonDescription = reasonText.Length <= SddReturnEvent.ReasonDescriptionMaxLength ? reasonText : reasonText[..SddReturnEvent.ReasonDescriptionMaxLength],
            Amount = item.Amount,
            BankFee = fee2,
            SourceFile = fileName,
            MandateAction = action,
            ReversalJournalId = journalId,
            ProcessedAt = actor.UtcNow,
            ProcessedBy = actor.Id,
        };
        await events.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return row;
    }
}
