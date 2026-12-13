// <copyright file="SettleSddBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="SettleSddBatchCommand"/>.</summary>
/// <param name="store">The batch store.</param>
/// <param name="batches">The batches.</param>
/// <param name="items">The debits.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="ledgerAccounts">The configured ledger accounts.</param>
/// <param name="poster">The journal poster.</param>
/// <param name="reconciler">The receivable reconciler.</param>
/// <param name="translator">The translations.</param>
/// <param name="actor">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The ledger, the receivables and the bank account are booked together.")]
public sealed class SettleSddBatchCommandHandler(
    SddBatchStore store,
    IRepository<SddCollectionBatch> batches,
    IRepository<SddCollectionItem> items,
    IRepository<BankAccount> bankAccounts,
    TreasuryLedgerAccounts ledgerAccounts,
    LedgerSourcePoster poster,
    ReceivableReconciler reconciler,
    ITranslator translator,
    ClosingActor actor,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SettleSddBatchCommand, SddCollectionBatchDto>
{
    /// <summary>The journal source of a collected debit.</summary>
    public const string Source = "sdd_collection_item";

    private const string Currency = "EUR";

    /// <inheritdoc/>
    public Task<SddCollectionBatchDto> Handle(SettleSddBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = Currency, Description = description };

    private async Task<SddCollectionBatchDto> HandleCoreAsync(SettleSddBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(batch.Status, SddBatchStatuses.Settled, StringComparison.Ordinal))
        {
            return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(batch.Status, SddBatchStatuses.Submitted, StringComparison.Ordinal))
        {
            throw SddCollectionErrors.NotSubmitted();
        }

        var date = request.ValueDate.Value ?? batch.CollectionDate;
        var account = await bankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var bank = TreasuryLedgerAccounts.BankOf(account, "bank_account_id");
        var customers = await ledgerAccounts.ConfiguredAsync("sdd_receivables_account_code", "bank_account_id", cancellationToken).ConfigureAwait(false);
        var rows = await store.ItemsAsync(batch.Id, cancellationToken).ConfigureAwait(false);
        var collected = 0m;
        foreach (var item in rows.Where(r => string.Equals(r.Status, SddCollectionItemStatuses.Pending, StringComparison.Ordinal)))
        {
            await CollectAsync(batch, item, date, bank, customers, cancellationToken).ConfigureAwait(false);
            collected += item.Amount;
        }

        account.ApplyMovement(collected);
        bankAccounts.Update(account);
        batch.Status = SddBatchStatuses.Settled;
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }

    private async Task CollectAsync(SddCollectionBatch batch, SddCollectionItem item, DateOnly date, Guid bank, Guid customers, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["batch"] = batch.BatchReference, ["reference"] = item.EndToEndId };
        var description = await translator.TranslateAsync("treasury.sdd.collection_posting", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"SDD collection batch {batch.BatchReference} ({item.EndToEndId})";
        _ = await poster.PostAsync(
            new SourcePosting(
                Source,
                item.Id,
                date,
                description,
                [Line(bank, item.Amount, 0m, description), Line(customers, 0m, item.Amount, description)],
                batch.BatchReference,
                SourcePosting.NewEntryNumber("SDD")),
            cancellationToken).ConfigureAwait(false);
        _ = await reconciler.AllocateAsync(
            new AllocationInput(item.ReceivableItemId, AllocationType.Payment.ToWire(), item.Amount, date, SourceId: null, item.EndToEndId, description),
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        item.Status = SddCollectionItemStatuses.Collected;
        items.Update(item);
    }
}
