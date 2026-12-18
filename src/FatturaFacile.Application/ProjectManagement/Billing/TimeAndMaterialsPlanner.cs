// <copyright file="TimeAndMaterialsPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Plans the time and materials draft of a billing contract (Mod 081). The sources are the hours that wait in the billing queue
/// (approved by the project manager, billable, not invoiced) and the approved billable costs other than labour, which include the
/// approved lines of expense reports. Hours are billed at the rate card of the contract, else at the rate frozen on the entry;
/// costs carry the markup of the contract. The cap of the contract bounds everything billed: lines are cut at it and the part over
/// the cap is waived.
/// </summary>
/// <param name="entries">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="rateCards">The rate cards.</param>
/// <param name="events">The billing events.</param>
/// <param name="staff">The people.</param>
/// <param name="wording">The wording of the invoices.</param>
/// <param name="retainer">The retainer.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class TimeAndMaterialsPlanner(
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjRateCard> rateCards,
    IRepository<PrjBillingEvent> events,
    TimesheetStaff staff,
    BillingWording wording,
    RetainerBook retainer)
{
    private const string HoursKind = "hours";
    private const string CostKind = "cost";

    /// <summary>Plans the draft up to a date.</summary>
    /// <param name="project">The project.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="upTo">The last day billed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<TimeAndMaterialsPlan> PlanAsync(PrjProject project, PrjBillingContract contract, DateOnly upTo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(contract);
        return PlanCoreAsync(project, contract, upTo, cancellationToken);
    }

    /// <summary>Plans the draft of a project without contract: hours at the rate they carry, costs at cost, no cap and no retainer.</summary>
    /// <param name="project">The project.</param>
    /// <param name="upTo">The last day billed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<TimeAndMaterialsPlan> PlanProjectAsync(PrjProject project, DateOnly upTo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return PlanCoreAsync(project, contract: null, upTo, cancellationToken);
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<decimal?> RateAsync(PrjBillingContract? contract, CancellationToken cancellationToken)
    {
        var card = contract?.RateCardId is { } cardId ? await rateCards.GetByIdAsync(cardId, cancellationToken).ConfigureAwait(false) : null;
        return card?.BillRate;
    }

    private async Task<TimeAndMaterialsPlan> PlanCoreAsync(PrjProject project, PrjBillingContract? contract, DateOnly upTo, CancellationToken cancellationToken)
    {
        var covered = await retainer.CoveredEntryIdsAsync(contract, cancellationToken).ConfigureAwait(false);
        var sheets = (await entries
            .ListAsync(
                e => e.ProjectId == project.Id && e.BillingStatus == PrjTimesheetVocabulary.ReadyToBill && e.IsBillable && e.InvoiceId == null && e.WorkDate <= upTo,
                cancellationToken).ConfigureAwait(false)).Where(e => !covered.Contains(e.Id)).OrderBy(e => e.WorkDate).ToList();
        var found = (await costs
            .ListAsync(
                c => c.ProjectId == project.Id && c.ApprovalStatus == PrjCostVocabulary.Approved && c.IsBillable && c.CostSourceType != PrjCostVocabulary.TimesheetSource && c.InvoiceId == null && c.IncurredDate <= upTo,
                cancellationToken).ConfigureAwait(false)).OrderBy(c => c.IncurredDate).ToList();
        var rate = await RateAsync(contract, cancellationToken).ConfigureAwait(false);
        var names = await staff.NamesAsync(sheets.Select(e => e.UserId), cancellationToken).ConfigureAwait(false);
        var currency = string.IsNullOrEmpty(project.Currency) ? "EUR" : project.Currency;
        var fallbackName = contract is null
            ? await wording.StaffAsync(currency, cancellationToken).ConfigureAwait(false)
            : await wording.StaffAsync(contract, cancellationToken).ConfigureAwait(false);
        var drafts = new List<PlanLine>();
        foreach (var group in sheets.GroupBy(e => (e.UserId, Rate: rate ?? e.ChargeRate)))
        {
            var hours = Math.Round(group.Sum(e => e.HoursWorked), 2, MidpointRounding.AwayFromZero);
            var unit = CostFigures.Amount(group.Key.Rate);
            var gross = CostFigures.Amount(hours * unit);
            var description = $"{project.ProjectNumber} - {names.GetValueOrDefault(group.Key.UserId, fallbackName)} ({Day(group.Min(e => e.WorkDate))} - {Day(group.Max(e => e.WorkDate))})";
            drafts.Add(new PlanLine(
                new TimeAndMaterialsLineDto { Kind = HoursKind, Description = description, Quantity = hours, UnitPrice = unit, Uom = "HR", Hours = hours, Gross = gross, Cost = gross },
                [.. group.Select(e => e.Id)],
                []));
        }

        foreach (var cost in found)
        {
            var basis = CostFigures.Amount(cost.TotalCost);
            var recharged = TimeAndMaterialsCalculator.WithMarkup(basis, contract?.MarkupPercent ?? 0m);
            var description = $"{project.ProjectNumber} - {cost.Description ?? cost.CostCategory} ({Day(cost.IncurredDate)})";
            drafts.Add(new PlanLine(
                new TimeAndMaterialsLineDto { Kind = CostKind, Description = description, Quantity = 1m, UnitPrice = recharged, Uom = null, Hours = 0m, Gross = recharged, Cost = basis },
                [],
                [cost.Id]));
        }

        var billedSoFar = contract?.CapAmount is null
            ? 0m
            : (await events.ListAsync(e => e.ProjectId == project.Id && e.EventType == PrjBillingVocabulary.EventTimeAndMaterials && e.InvoiceId != null, cancellationToken).ConfigureAwait(false)).Sum(e => e.BillingAmount);
        var cap = TimeAndMaterialsCalculator.ApplyCap([.. drafts.Select(d => d.Line.Gross)], contract?.CapAmount, billedSoFar);
        var capped = contract is null ? string.Empty : await wording.CappedAsync(contract, cancellationToken).ConfigureAwait(false);
        var lines = new List<PlanLine>(drafts.Count);
        for (var index = 0; index < drafts.Count; index++)
        {
            var line = drafts[index].Line with { Amount = cap.Billed[index] };
            if (line.Amount < line.Gross)
            {
                line = line with { Quantity = 1m, UnitPrice = line.Amount, Uom = null, Description = $"{line.Description} [{capped}]" };
            }

            lines.Add(drafts[index] with { Line = line });
        }

        var labour = lines.Where(l => string.Equals(l.Line.Kind, HoursKind, StringComparison.Ordinal)).ToList();
        var recharges = lines.Where(l => string.Equals(l.Line.Kind, CostKind, StringComparison.Ordinal)).ToList();
        return new TimeAndMaterialsPlan(
            lines,
            Math.Round(labour.Sum(l => l.Line.Hours), 2, MidpointRounding.AwayFromZero),
            CostFigures.Amount(labour.Sum(l => l.Line.Amount)),
            CostFigures.Amount(recharges.Sum(l => l.Line.Cost)),
            CostFigures.Amount(recharges.Sum(l => l.Line.Amount - l.Line.Cost)),
            CostFigures.Amount(lines.Sum(l => l.Line.Amount)),
            cap.CappedOut);
    }
}
