// <copyright file="RevenueRecognizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>
/// Runs the revenue recognition of a project for an accounting date (Mod 081). Costs of the projects that recognise revenue are capitalised
/// into work in progress as they are approved; each run releases the cost of revenue of the period from it and adjusts the contract asset
/// (unbilled revenue) by the change of recognised minus invoiced revenue, so the revenue of the result equals the recognised revenue
/// whatever invoices were issued; a negative contract asset means billing in excess of recognised revenue. The expected loss of an onerous
/// contract is not provisioned here (the valuation run does it). Runs are cumulative and must follow the order of their dates.
/// </summary>
/// <param name="recognitions">The runs.</param>
/// <param name="summaries">The financial summaries.</param>
/// <param name="costing">The costs of the projects.</param>
/// <param name="budget">The budget at completion.</param>
/// <param name="invoices">The invoices of the projects.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RevenueRecognizer(
    IRepository<PrjRevenueRecognition> recognitions,
    IRepository<PrjFinancialSummary> summaries,
    ProjectCosting costing,
    BudgetAtCompletionReader budget,
    ProjectInvoiceReader invoices,
    ProjectLedgerPoster ledger,
    ICurrentUserService currentUser,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Runs the recognition; the caller owns the transaction.</summary>
    /// <param name="project">The project.</param>
    /// <param name="date">The accounting date.</param>
    /// <param name="overridePercent">The completion percentage stated by a manager, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The project is closed or a run exists for the date or a later one.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The project cannot be recognised that way.</exception>
    public Task<PrjRevenueRecognition> RecognizeAsync(PrjProject project, DateOnly date, decimal? overridePercent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return RecognizeCoreAsync(project, date, overridePercent, cancellationToken);
    }

    private static string Text(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static void Assert(PrjProject project, DateOnly date, decimal? overridePercent, decimal bac, PrjRevenueRecognition? previous)
    {
        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw RecognitionErrors.ProjectClosed(project.ProjectNumber, project.Status);
        }

        if (project.RevenueRecognitionMethod is null)
        {
            throw RecognitionErrors.NoMethod();
        }

        var poc = string.Equals(project.RevenueRecognitionMethod, PrjVocabulary.RecognitionPercentage, StringComparison.Ordinal);
        if (overridePercent is not null && !poc)
        {
            throw RecognitionErrors.PercentageOnlyPoc();
        }

        if (poc && overridePercent is null && bac == 0m)
        {
            throw RecognitionErrors.BudgetRequired();
        }

        if (previous is not null && previous.AccountingPeriodDate >= date)
        {
            throw previous.AccountingPeriodDate == date ? RecognitionErrors.AlreadyRecognisedForDate() : RecognitionErrors.AlreadyRecognisedLater();
        }
    }

    private async Task<PrjRevenueRecognition> RecognizeCoreAsync(PrjProject project, DateOnly date, decimal? overridePercent, CancellationToken cancellationToken)
    {
        var bac = await budget.ReadAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var previous = (await recognitions.ListAsync(r => r.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.AccountingPeriodDate).FirstOrDefault();
        Assert(project, date, overridePercent, bac, previous);
        await costing.RollupAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var summary = (await summaries.GetByIdAsync((await summaries.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))[0].Id, cancellationToken).ConfigureAwait(false))!;
        var actualCost = summary.TotalActualCost;
        var billed = await invoices.BilledRevenueAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var figures = RevenueMath.Recognise(project.RevenueRecognitionMethod, project.Status, project.ContractValue, actualCost, bac, overridePercent);
        var assetBalance = figures.Revenue - billed;
        var assetAdjustment = CostFigures.Amount(assetBalance - (previous?.ContractAssetBalance ?? 0m));
        var costRelease = CostFigures.Amount(figures.CostOfRevenue - (previous?.CumulativeCostOfRevenue ?? 0m));
        var posts = assetAdjustment != 0m || costRelease != 0m;
        var run = new PrjRevenueRecognition
        {
            ProjectId = project.Id,
            AccountingPeriodDate = date,
            RecognitionMethod = project.RevenueRecognitionMethod,
            ContractValue = CostFigures.Amount(project.ContractValue),
            CumulativeActualCost = CostFigures.Amount(actualCost),
            EstimatedTotalCostEac = CostFigures.Amount(figures.EstimatedTotalCost),
            CostCompletionPercentage = CostFigures.Amount(figures.Ratio * 100m),
            CumulativeRecognizedRevenue = CostFigures.Amount(figures.Revenue),
            PeriodRevenueAdjustment = CostFigures.Amount(figures.Revenue - (previous?.CumulativeRecognizedRevenue ?? 0m)),
            CumulativeBilledRevenue = billed,
            ContractAssetBalance = CostFigures.Amount(assetBalance),
            PeriodContractAssetAdjustment = assetAdjustment,
            CumulativeCostOfRevenue = CostFigures.Amount(figures.CostOfRevenue),
            PeriodCostOfRevenue = costRelease,
            IsPostedToGl = posts,
            PostedAt = posts ? clock.GetUtcNow().UtcDateTime : null,
            RecognizedBy = currentUser.UserId,
        };
        run.AssignCompany(project.CompanyId);
        run.EnsureIdentity();
        var description = $"Project revenue recognition: {project.RevenueRecognitionMethod} ({Text(run.CostCompletionPercentage)}%)";
        _ = await ledger
            .PostRevenueAsync(new RevenuePosting(ProjectLedgerPoster.RecognitionSource, run.Id, date, description, "PRJ-REV-REC", project.Id, assetAdjustment, costRelease), cancellationToken)
            .ConfigureAwait(false);
        await recognitions.AddAsync(run, cancellationToken).ConfigureAwait(false);
        summary.TotalRecognizedRevenue = run.CumulativeRecognizedRevenue;
        await journal.RecordAsync(
            project,
            "revenue_recognized",
            $"Recognised revenue {Text(run.CumulativeRecognizedRevenue)} as of {date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} ({project.RevenueRecognitionMethod})",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["cumulative_recognized_revenue"] = run.CumulativeRecognizedRevenue,
                ["contract_asset_balance"] = run.ContractAssetBalance,
                ["cumulative_cost_of_revenue"] = run.CumulativeCostOfRevenue,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return run;
    }
}
