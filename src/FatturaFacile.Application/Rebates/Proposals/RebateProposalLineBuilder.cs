// <copyright file="RebateProposalLineBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Builds the analytical breakdown of a settlement proposal (Laravel "SettlementProposalService::buildLines"): the contributions, the
/// invoices and credit notes of the latest accrual run with their share of the volume rebate (the last row takes the rounding remainder),
/// and the fixed bonus.
/// </summary>
/// <param name="contributions">The contributions.</param>
/// <param name="runs">The accrual runs.</param>
/// <param name="runLines">The invoices attributed to the accrual runs.</param>
/// <param name="lines">The rows of the settlements.</param>
public sealed class RebateProposalLineBuilder(
    IRepository<RebateContribution> contributions,
    IRepository<RebateAccrualRun> runs,
    IRepository<RebateAccrualLine> runLines,
    IRepository<RebateSettlementLine> lines)
{
    /// <summary>Builds and stages the rows of a proposal.</summary>
    /// <param name="settlement">The proposal.</param>
    /// <param name="agreement">The agreement.</param>
    /// <param name="accruals">The accruals of the proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows staged.</returns>
    public Task<IReadOnlyList<RebateSettlementLine>> BuildAsync(RebateSettlement settlement, RebateAgreement agreement, IReadOnlyList<RebateAccrual> accruals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(accruals);
        return BuildCoreAsync(settlement, agreement, accruals, cancellationToken);
    }

    private async Task<IReadOnlyList<RebateSettlementLine>> BuildCoreAsync(RebateSettlement settlement, RebateAgreement agreement, IReadOnlyList<RebateAccrual> accruals, CancellationToken cancellationToken)
    {
        var staged = new List<RebateSettlementLine>();
        var accrualIds = accruals.Select(a => (Guid?)a.Id).ToList();
        var due = (await contributions.ListAsync(c => accrualIds.Contains(c.AccrualId), cancellationToken).ConfigureAwait(false)).OrderBy(c => c.DueOn).ThenBy(c => c.Id).ToList();
        var contributionTotal = due.Sum(c => c.Amount);
        var volumeRebate = RebateTierCalculator.Round(settlement.Amount - contributionTotal);
        foreach (var item in due)
        {
            staged.Add(await StageAsync(settlement, new RebateSettlementLine(settlement.Id, RebateSettlementLineTypes.Contribution, passiveInvoiceId: null, item.Description, item.DueOn, item.Amount, item.Amount), cancellationToken).ConfigureAwait(false));
        }

        var runIds = accruals.Where(a => a.AccrualRunId is not null).Select(a => a.AccrualRunId).Distinct().ToList();
        var latest = (await runs.ListAsync(r => runIds.Contains(r.Id) && r.Status == RebateAccrualRunStatuses.Posted, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.PeriodEnd).ThenBy(r => r.Id).FirstOrDefault();
        if (latest is null)
        {
            return staged;
        }

        var latestId = latest.Id;
        var invoices = (await runLines.ListAsync(l => l.AccrualRunId == latestId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.InvoiceDate).ThenBy(l => l.Id).ToList();
        var fixedBonus = string.Equals(agreement.RebateType, RebateTypes.FixedBonus, StringComparison.Ordinal);
        var distributed = 0m;
        for (var index = 0; index < invoices.Count; index++)
        {
            var invoice = invoices[index];
            var share = 0m;
            if (!fixedBonus && latest.BaseAmount != 0m)
            {
                share = index == invoices.Count - 1
                    ? volumeRebate - distributed
                    : RebateTierCalculator.Round(invoice.NetAmount * volumeRebate / latest.BaseAmount);
                distributed += share;
            }

            var type = string.Equals(invoice.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal) ? RebateSettlementLineTypes.CreditNote : RebateSettlementLineTypes.Invoice;
            staged.Add(await StageAsync(settlement, new RebateSettlementLine(settlement.Id, type, invoice.PassiveInvoiceId, invoice.InvoiceNumber, invoice.InvoiceDate, invoice.NetAmount, RebateTierCalculator.Round(share)), cancellationToken).ConfigureAwait(false));
        }

        if (fixedBonus && volumeRebate > 0m)
        {
            staged.Add(await StageAsync(settlement, new RebateSettlementLine(settlement.Id, RebateSettlementLineTypes.Bonus, passiveInvoiceId: null, agreement.Code, latest.PeriodEnd, latest.BaseAmount, volumeRebate), cancellationToken).ConfigureAwait(false));
        }

        return staged;
    }

    private async Task<RebateSettlementLine> StageAsync(RebateSettlement settlement, RebateSettlementLine line, CancellationToken cancellationToken)
    {
        line.AssignTenant(settlement.TenantId);
        await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        return line;
    }
}
