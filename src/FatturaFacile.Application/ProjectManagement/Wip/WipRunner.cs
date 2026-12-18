// <copyright file="WipRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>
/// Period-end valuation of the work in progress of projects (Mod 081, lavori in corso su ordinazione). The valuation delegates the
/// recognition and its double-entry booking (contract asset against revenue, cost of revenue released from WIP) to the
/// <see cref="RevenueRecognizer"/> and records the outcome as a run: cost to cost (ratio = actual cost over the estimated total cost),
/// completed contract (nothing until the project is completed, then everything) or milestone progress (ratio = value of the completed
/// milestones over the contract value). A run is idempotent per project and period end: a second request returns it and books nothing
/// again. The difference between recognised and billed revenue is the contract asset (positive) or the contract liability (negative); the
/// provision of the expected loss of an onerous contract is booked as the change against the previous run. The caller owns the transaction.
/// </summary>
/// <param name="runs">The valuation runs.</param>
/// <param name="recognitions">The recognition runs.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="projects">The projects.</param>
/// <param name="contracts">The billing contracts.</param>
/// <param name="recognizer">The recognizer.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class WipRunner(
    IRepository<PrjWipValuationRun> runs,
    IRepository<PrjRevenueRecognition> recognitions,
    IRepository<PrjMilestone> milestones,
    IRepository<PrjProject> projects,
    BillingBook contracts,
    RevenueRecognizer recognizer,
    ProjectLedgerPoster ledger,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    /// <summary>Values one project at a period end.</summary>
    /// <param name="project">The project.</param>
    /// <param name="periodEnd">The period end.</param>
    /// <param name="method">The valuation method; the one that fits the project when not sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="FieldRuleViolationException">The method does not fit the project.</exception>
    public Task<WipOutcome> RunAsync(PrjProject project, DateOnly periodEnd, string? method, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return RunCoreAsync(project, periodEnd, method, cancellationToken);
    }

    /// <summary>
    /// Values every open project that has a recognition method (the ledger capitalises the costs of those only); the projects that cannot
    /// be valued are reported with the reason instead of stopping the batch.
    /// </summary>
    /// <param name="periodEnd">The period end.</param>
    /// <param name="method">The valuation method, if the same one is imposed on all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs and the projects skipped.</returns>
    public async Task<WipBatch> RunBatchAsync(DateOnly periodEnd, string? method, CancellationToken cancellationToken)
    {
        string[] final = [.. PrjVocabulary.FinalStatuses];
        var open = (await projects.ListAsync(p => p.RevenueRecognitionMethod != null && !final.Contains(p.Status), cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.ProjectNumber, StringComparer.Ordinal);
        var done = new List<WipOutcome>();
        var skipped = new List<WipSkipped>();
        foreach (var project in open)
        {
            try
            {
                done.Add(await RunCoreAsync(project, periodEnd, method, cancellationToken).ConfigureAwait(false));
            }
            catch (DomainException refusal)
            {
                skipped.Add(new WipSkipped(project.Id, refusal.Message));
            }
        }

        return new WipBatch(done, skipped);
    }

    private async Task<WipOutcome> RunCoreAsync(PrjProject project, DateOnly periodEnd, string? method, CancellationToken cancellationToken)
    {
        var existing = (await runs.ListAsync(r => r.ProjectId == project.Id && r.PeriodEndDate == periodEnd, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return new WipOutcome(existing, Replayed: true);
        }

        var chosen = method ?? (string.Equals(project.RevenueRecognitionMethod, PrjVocabulary.RecognitionCompleted, StringComparison.Ordinal)
            ? PrjBillingVocabulary.WipCompletedContract
            : PrjBillingVocabulary.WipCostToCost);
        var stated = await PrepareAsync(project, chosen, cancellationToken).ConfigureAwait(false);
        var recognition = (await recognitions.ListAsync(r => r.ProjectId == project.Id && r.AccountingPeriodDate == periodEnd, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? await recognizer.RecognizeAsync(project, periodEnd, stated, cancellationToken).ConfigureAwait(false);
        var contract = await contracts.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var standard = WipFiscal.Standard(contract?.FiscalJurisdiction ?? BillingRules.DefaultJurisdiction(project.Currency));
        var ratio = Math.Round(recognition.CostCompletionPercentage / 100m, 6, MidpointRounding.AwayFromZero);
        var run = new PrjWipValuationRun
        {
            ProjectId = project.Id,
            RevenueRecognitionId = recognition.Id,
            PeriodEndDate = periodEnd,
            ValuationMethod = chosen,
            AccountingStandard = standard,
            CumulativeActualCostToDate = recognition.CumulativeActualCost,
            EstimatedTotalCostAtCompletion = recognition.EstimatedTotalCostEac,
            CompletionRatio = ratio,
            RecognizedRevenueToDate = recognition.CumulativeRecognizedRevenue,
            BilledToDate = recognition.CumulativeBilledRevenue,
            WipAssetOrDeferredRevenueDiff = recognition.ContractAssetBalance,
            ExpectedLossProvision = WipFiscal.ExpectedLossProvision(recognition.ContractValue, recognition.EstimatedTotalCostEac, ratio),
            GlJournalEntryId = await ledger.EntryIdAsync(ProjectLedgerPoster.RecognitionSource, recognition.Id, cancellationToken).ConfigureAwait(false),
            Status = PrjBillingVocabulary.WipPosted,
            RunBy = currentUser.UserId,
        };
        run.AssignCompany(project.CompanyId);
        run.EnsureIdentity();
        await ProvisionAsync(project, run, cancellationToken).ConfigureAwait(false);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new WipOutcome(run, Replayed: false);
    }

    [SuppressMessage("Style", "IDE0046:Convert to conditional expression", Justification = "Guards read better as statements.")]
    private async Task<decimal?> PrepareAsync(PrjProject project, string method, CancellationToken cancellationToken)
    {
        if (!PrjBillingVocabulary.WipMethods.Contains(method, StringComparer.Ordinal))
        {
            throw RecognitionErrors.UnknownWipMethod();
        }

        var recognitionMethod = string.Equals(method, PrjBillingVocabulary.WipCompletedContract, StringComparison.Ordinal)
            ? PrjVocabulary.RecognitionCompleted
            : PrjVocabulary.RecognitionPercentage;
        if (project.RevenueRecognitionMethod is null)
        {
            throw RecognitionErrors.WipMethodRequired();
        }

        if (!string.Equals(project.RevenueRecognitionMethod, recognitionMethod, StringComparison.Ordinal))
        {
            throw RecognitionErrors.WipMethodMismatch(project.RevenueRecognitionMethod);
        }

        return string.Equals(method, PrjBillingVocabulary.WipMilestoneProgress, StringComparison.Ordinal)
            ? await MilestonePercentAsync(project, cancellationToken).ConfigureAwait(false)
            : null;
    }

    private async Task<decimal> MilestonePercentAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var found = await milestones.ListAsync(m => m.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var values = found.Select(m => (m.IsCompleted, Value: m.BillingAmount > 0m ? m.BillingAmount : project.ContractValue * m.BillingPercentage / 100m)).ToList();
        var total = values.Sum(v => v.Value);
        if (total <= 0m || project.ContractValue <= 0m)
        {
            throw RecognitionErrors.MilestonesWithoutValue();
        }

        var done = values.Where(v => v.IsCompleted).Sum(v => v.Value);
        return Math.Round(Math.Min(done / project.ContractValue, 1m) * 100m, 4, MidpointRounding.AwayFromZero);
    }

    private async Task ProvisionAsync(PrjProject project, PrjWipValuationRun run, CancellationToken cancellationToken)
    {
        var previous = (await runs.ListAsync(r => r.ProjectId == project.Id && r.PeriodEndDate < run.PeriodEndDate, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.PeriodEndDate).FirstOrDefault();
        var delta = CostFigures.Amount(run.ExpectedLossProvision - (previous?.ExpectedLossProvision ?? 0m));
        if (delta == 0m)
        {
            return;
        }

        await ledger.PostProvisionAsync(run.Id, project.Id, run.PeriodEndDate, delta, cancellationToken).ConfigureAwait(false);
    }
}
