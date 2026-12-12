// <copyright file="RebatePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// Turns the accruals, the accrual runs and the settlements of an agreement into their response shapes.
/// </summary>
public static class RebatePresenter
{
    /// <summary>Presents an accrual (Laravel "AccrualResource").</summary>
    /// <param name="accrual">The accrual.</param>
    /// <returns>The accrual as the API shows it.</returns>
    public static RebateAccrualDto Present(RebateAccrual accrual)
    {
        ArgumentNullException.ThrowIfNull(accrual);
        return new RebateAccrualDto(accrual.Id, accrual.AgreementId, accrual.AsOf, accrual.BaseAmount, accrual.CumulativeRebate, accrual.RebateAmount, accrual.AppliedRatePercent, accrual.Status, accrual.SettlementId, accrual.CreatedAt);
    }

    /// <summary>Presents an accrual run with its invoices (Laravel "AccrualRunResource").</summary>
    /// <param name="run">The run.</param>
    /// <param name="lines">The invoices attributed to the run.</param>
    /// <returns>The run as the API shows it.</returns>
    public static RebateAccrualRunDto Present(RebateAccrualRun run, IEnumerable<RebateAccrualLine> lines)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(lines);
        IReadOnlyList<RebateAccrualLineDto> shown =
        [
            .. lines.OrderBy(l => l.InvoiceDate).ThenBy(l => l.Id).Select(l => new RebateAccrualLineDto(l.PassiveInvoiceId, l.InvoiceNumber, l.DocumentType, l.InvoiceDate, l.NetAmount)),
        ];
        return new RebateAccrualRunDto(run.Id, run.AgreementId, run.PeriodStart, run.PeriodEnd, run.Status, run.BaseAmount, run.CumulativeRebate, run.DeltaAmount, run.JournalEntryId, run.ReversalJournalEntryId, run.ReversedAt, run.ReversalReason, shown, run.CreatedAt);
    }

    /// <summary>Presents a settlement (Laravel "SettlementResource").</summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="agreement">The agreement, or <see langword="null"/> to leave it out.</param>
    /// <param name="accruals">The settled accruals, or <see langword="null"/> to leave them out.</param>
    /// <returns>The settlement as the API shows it.</returns>
    public static RebateSettlementDto Present(RebateSettlement settlement, RebateAgreement? agreement, IEnumerable<RebateAccrual>? accruals)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        var brief = agreement is null ? null : new RebateSettlementAgreementDto(agreement.Id, agreement.Code, agreement.Name, agreement.Direction);
        IReadOnlyList<RebateAccrualDto>? settled = accruals is null ? null : [.. accruals.OrderBy(a => a.AsOf).ThenBy(a => a.Id).Select(Present)];
        return new RebateSettlementDto(settlement.Id, settlement.AgreementId, brief, settlement.Amount, settlement.Currency, settlement.SettlementType, settlement.CreditNoteId, settlement.SettledOn, settlement.Notes, settlement.Status, settlement.CreditNoteId, settled, settlement.CreatedAt);
    }
}
