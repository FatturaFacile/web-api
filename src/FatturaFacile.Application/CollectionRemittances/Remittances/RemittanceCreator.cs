// <copyright file="RemittanceCreator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Writes a planned remittance: the receivables, the mandate sequences, the credit line, the entry and the files.</summary>
/// <param name="planner">The planner.</param>
/// <param name="batches">The remittances.</param>
/// <param name="items">The receivables.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="drawing">The credit lines.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="files">The files.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RemittanceCreator(
    RemittancePlanner planner,
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<CollectionRemittanceItem> items,
    IRepository<DirectDebitMandate> mandates,
    CreditLineDrawing drawing,
    RemittanceLedger ledger,
    RemittanceFileWriter files,
    RemittancePresenter presenter,
    IUnitOfWork unitOfWork)
{
    /// <summary>Creates a remittance.</summary>
    /// <param name="input">The receivables and terms.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The remittance.</returns>
    public Task<RemittanceBatchDto> CreateAsync(RemittanceInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CreateCoreAsync(input, cancellationToken);
    }

    private static List<CollectionRemittanceItem> Items(RemittancePlan plan, CollectionRemittanceBatch batch)
    {
        var costs = plan.Interest + plan.Commission;
        var proSoluto = string.Equals(plan.AccountingMode, AccountingModes.ProSoluto, StringComparison.Ordinal);
        var remaining = proSoluto ? costs : 0m;
        List<CollectionRemittanceItem> rows = [];
        foreach (var (index, entry) in plan.Entries.Index())
        {
            var fee = 0m;
            if (proSoluto)
            {
                fee = index == plan.Entries.Count - 1 ? remaining : RemittanceMath.Money(entry.Line.Amount * costs / plan.TotalAmount);
                remaining -= fee;
            }

            var sepaCore = string.Equals(entry.Mandate?.SchemeType, MandateSchemes.SepaCore, StringComparison.Ordinal);
            rows.Add(new CollectionRemittanceItem
            {
                BatchId = batch.Id,
                InstallmentId = entry.InstallmentId,
                CustomerId = entry.CustomerId,
                MandateId = entry.Mandate?.Id,
                Amount = entry.Line.Amount,
                AdvanceAmount = entry.Advance,
                FeeAmount = fee,

                // The 8 week unconditional refund right of the SEPA Core debtor starts at the collection date.
                RefundWindowEndsAt = sepaCore ? batch.ExecutionDate.AddDays(56) : null,
                DueDate = entry.Line.DueDate,
                SequenceType = entry.Line.SequenceType,
                EndToEndId = entry.Line.EndToEndId,
                QrrReference = entry.Line.QrrReference,
                MandateReference = entry.Line.MandateReference,
                DebtorIban = entry.Line.DebtorIban.Length > 0 ? entry.Line.DebtorIban : null,
                DebtorAbi = entry.Line.DebtorAbi,
                DebtorCab = entry.Line.DebtorCab,
            });
        }

        return rows;
    }

    private async Task<RemittanceBatchDto> CreateCoreAsync(RemittanceInput input, CancellationToken cancellationToken)
    {
        var numbers = await batches.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var number = numbers.Count == 0 ? 1 : numbers.Max(b => b.BatchNumber) + 1;
        var plan = await planner.PlanAsync(input, number, cancellationToken).ConfigureAwait(false);
        if (plan.Errors.Count > 0)
        {
            throw CollectionErrors.ValidationFailed(plan.Errors);
        }

        var batch = new CollectionRemittanceBatch
        {
            CompanyBankAccountId = plan.Account.Id,
            BankCreditLineId = plan.CreditLine?.Id,
            BatchNumber = number,
            RemittanceDate = input.RemittanceDate!.Value,
            ExecutionDate = input.ExecutionDate!.Value,
            BatchType = input.BatchType!,
            AccountingMode = plan.AccountingMode,
            Status = CollectionBatchStatuses.Validated,
            Currency = plan.Currency,
            TotalAmount = plan.TotalAmount,
            AdvancePercentage = plan.AdvancePercentage,
            AdvanceAmount = plan.AdvanceAmount,
            CreditLineLimitUsed = plan.AdvanceAmount,
            AccruedInterestEstimate = plan.Interest,
            CommissionAmount = plan.Commission,
            GraceDays = input.GraceDays ?? 5,
            CreditorIdentifier = plan.Entries.Select(e => e.Mandate?.CreditorIdentifier).FirstOrDefault(i => i is not null),
            SiaCode = input.SiaCode,
            FactorName = input.FactorName,
            FactorIban = input.FactorIban,
            Pain008Version = input.Pain008Version ?? "001.08",
        };
        var rows = Items(plan, batch);
        if (plan.CreditLine is { } line)
        {
            drawing.Reserve(line, plan.AdvanceAmount);
        }

        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await items.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        foreach (var entry in plan.Entries)
        {
            if (entry.Mandate is { } mandate)
            {
                var sequence = entry.Line.SequenceType!;
                mandate.SequenceType = string.Equals(sequence, MandateSequenceTypes.First, StringComparison.Ordinal) ? MandateSequenceTypes.Recurring : sequence;
                mandate.LastCollectionDate = batch.ExecutionDate;
                if (MandateSequenceTypes.ClosesMandate(sequence))
                {
                    mandate.Status = MandateStatuses.Expired;
                }

                mandates.Update(mandate);
            }
        }

        // The files are written first so that a malformed receivable cannot leave a remittance behind (the transaction rolls back).
        await files.WriteAsync(batch, plan.Account, [.. plan.Entries.Select(e => e.Line)], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        batch.PresentationJournalEntryId = await ledger.PresentationAsync(batch, rows, cancellationToken).ConfigureAwait(false);
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
