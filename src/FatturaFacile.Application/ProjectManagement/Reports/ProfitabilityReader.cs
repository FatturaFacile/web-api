// <copyright file="ProfitabilityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>
/// Profitability and forecast of a project, computed on demand from the source records (no stored totals are trusted). The revenue to date is
/// the recognised revenue for a project with a recognition method and the invoiced revenue for the others; the forecast uses the estimate at
/// completion of the earned value analysis; a negative forecast margin flags a loss-making contract for the accountant.
/// </summary>
/// <param name="costing">The costs of the projects.</param>
/// <param name="invoices">The invoices of the projects.</param>
/// <param name="queue">The billing queue.</param>
/// <param name="contracts">The billing contracts.</param>
/// <param name="budgets">The budgets.</param>
/// <param name="budgetAtCompletion">The budget at completion.</param>
/// <param name="recognitions">The recognition runs.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="entries">The time entries.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="commitments">The open purchase commitments.</param>
/// <param name="calendar">The calendar of the company.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read model, injected.")]
public sealed class ProfitabilityReader(
    ProjectCosting costing,
    ProjectInvoiceReader invoices,
    BillingQueueReader queue,
    BillingBook contracts,
    BudgetBook budgets,
    BudgetAtCompletionReader budgetAtCompletion,
    IRepository<PrjRevenueRecognition> recognitions,
    IRepository<PrjTask> tasks,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjMilestone> milestones,
    ProjectCommitments commitments,
    ITenantCalendar calendar)
{
    /// <summary>Builds the profitability report of a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<ProjectProfitabilityDto> ReportAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return ReportCoreAsync(project, cancellationToken);
    }

    /// <summary>Builds the forecast to completion of a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast.</returns>
    public Task<ProjectForecastDto> ForecastAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return ForecastCoreAsync(project, cancellationToken);
    }

    private static decimal Amount(decimal value) => CostFigures.Amount(value);

    private async Task<EvmFigures> EvmAsync(PrjProject project, decimal actualCost, CancellationToken cancellationToken)
    {
        var found = await tasks.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var (actual, planned) = EarnedValue.Ratios(project, found, today);
        return EarnedValue.Compute(await budgetAtCompletion.ReadAsync(project.Id, cancellationToken).ConfigureAwait(false), actual, planned, actualCost);
    }

    private async Task<ProjectProfitabilityDto> ReportCoreAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var byCategory = await costing.ActualByCategoryAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var actualCost = byCategory.Values.Sum();
        var billed = await invoices.BilledRevenueAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var last = (await recognitions.ListAsync(r => r.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.AccountingPeriodDate).FirstOrDefault();
        var recognises = project.RevenueRecognitionMethod is not null;
        var recognised = recognises ? last?.CumulativeRecognizedRevenue ?? 0m : billed;
        var grossMargin = recognised - actualCost;
        var evm = await EvmAsync(project, actualCost, cancellationToken).ConfigureAwait(false);
        var forecastRevenue = Math.Max(project.ContractValue, billed);
        var forecastMargin = forecastRevenue - evm.EstimateAtCompletion;
        var budget = await budgets.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var contract = await contracts.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var approved = await entries.ListAsync(e => e.ProjectId == project.Id && e.Status == PrjTimesheetVocabulary.EntryApproved, cancellationToken).ConfigureAwait(false);
        var totalHours = approved.Sum(e => e.HoursWorked);
        var billableHours = approved.Where(e => e.IsBillable).Sum(e => e.HoursWorked);
        return new ProjectProfitabilityDto
        {
            ProjectId = project.Id,
            ProjectNumber = project.ProjectNumber,
            Currency = project.Currency,
            RevenueRecognitionMethod = project.RevenueRecognitionMethod,
            ContractValue = Amount(project.ContractValue),
            Budget = new ProjectProfitabilityDto.BudgetFigures
            {
                Status = budget?.Status,
                Revenue = Amount(budget?.TotalRevenueBudget ?? 0m),
                Cost = Amount(budget?.TotalCostBudget ?? 0m),
                Margin = Amount(budget?.ProjectedMarginAmount ?? 0m),
            },
            Revenue = new ProjectProfitabilityDto.RevenueFigures
            {
                Billed = billed,
                DraftBilling = await invoices.DraftBillingAsync(project.Id, cancellationToken).ConfigureAwait(false),
                Recognised = Amount(recognised),
                UnbilledTimeAndMaterials = await queue.UnbilledValueAsync(project.Id, contract, cancellationToken).ConfigureAwait(false),
                ContractAssetBalance = Amount(last?.ContractAssetBalance ?? 0m),
            },
            Cost = new ProjectProfitabilityDto.CostSection
            {
                ByCategory = byCategory.ToDictionary(c => c.Key, c => Amount(c.Value), StringComparer.Ordinal),
                Actual = Amount(actualCost),
                Committed = await commitments.OpenAsync(project, cancellationToken).ConfigureAwait(false),
                WorkInProgress = recognises ? Amount(actualCost - (last?.CumulativeCostOfRevenue ?? 0m)) : 0m,
            },
            Margin = new ProjectProfitabilityDto.MarginFigures { GrossMargin = Amount(grossMargin), GrossMarginPercentage = CostFigures.Percent(grossMargin, recognised) },
            Forecast = new ProjectProfitabilityDto.ForecastFigures
            {
                EstimateAtCompletion = evm.EstimateAtCompletion,
                EstimateToComplete = evm.EstimateToComplete,
                ForecastRevenue = Amount(forecastRevenue),
                ForecastMargin = Amount(forecastMargin),
                ForecastMarginPercentage = CostFigures.Percent(forecastMargin, forecastRevenue),
                IsLossForecast = forecastMargin < 0m,
            },
            Hours = new ProjectProfitabilityDto.HoursFigures
            {
                Approved = Amount(totalHours),
                Billable = Amount(billableHours),
                BillableRatioPercentage = CostFigures.Percent(billableHours, totalHours),
            },
        };
    }

    private async Task<ProjectForecastDto> ForecastCoreAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var actualCost = (await costing.ActualByCategoryAsync(project.Id, cancellationToken).ConfigureAwait(false)).Values.Sum();
        var evm = await EvmAsync(project, actualCost, cancellationToken).ConfigureAwait(false);
        var billed = await invoices.BilledRevenueAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var draft = await invoices.DraftBillingAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var contract = await contracts.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var margin = project.ContractValue - evm.EstimateAtCompletion;
        var budget = await budgets.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var unbilled = (await milestones.ListAsync(m => m.ProjectId == project.Id && !m.IsBilled, cancellationToken).ConfigureAwait(false)).OrderBy(m => m.MilestoneDate);
        return new ProjectForecastDto
        {
            ProjectId = project.Id,
            ProjectNumber = project.ProjectNumber,
            Evm = evm,
            ProjectedMarginAmount = Amount(margin),
            ProjectedMarginPercentage = CostFigures.Percent(margin, project.ContractValue),
            RemainingBudget = await budgets.ReportAsync(project.Id, budget, cancellationToken).ConfigureAwait(false),
            Inflows = new ProjectForecastDto.InflowFigures
            {
                ContractValueToBill = Amount(Math.Max(project.ContractValue - billed - draft, 0m)),
                DraftInvoices = draft,
                UnbilledTimeAndMaterials = await queue.UnbilledValueAsync(project.Id, contract, cancellationToken).ConfigureAwait(false),
                Milestones =
                [
                    .. unbilled.Select(m => new ProjectForecastDto.MilestoneInflow
                    {
                        MilestoneId = m.Id,
                        Name = m.Name,
                        Date = m.MilestoneDate,
                        IsCompleted = m.IsCompleted,
                        Amount = Amount(m.BillingAmount > 0m ? m.BillingAmount : project.ContractValue * m.BillingPercentage / 100m),
                    }),
                ],
            },
            Outflows = new ProjectForecastDto.OutflowFigures { OpenCommitments = await commitments.OpenAsync(project, cancellationToken).ConfigureAwait(false), EstimateToComplete = evm.EstimateToComplete },
        };
    }
}
