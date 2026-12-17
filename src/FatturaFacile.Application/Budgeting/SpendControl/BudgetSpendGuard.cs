// <copyright file="BudgetSpendGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>
/// The spend lock: spend so far plus the amount asked must stay within the threshold of the budget; over it the rule decides.
/// Warnings, blocks and overrides are logged, a plain pass is not.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="checks">The checks.</param>
/// <param name="availability">The availability.</param>
/// <param name="coverage">The coverage.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="translator">The translator.</param>
public sealed class BudgetSpendGuard(
    IRepository<BudgetSpendRule> rules,
    IRepository<BudgetSpendCheck> checks,
    BudgetAvailabilityCalculator availability,
    BudgetOverrideCoverage coverage,
    ICurrentUserService currentUser,
    ITranslator translator)
{
    /// <summary>Gets the rule that governs a request: the most specific, then the highest priority, then the strictest.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The rule, or null.</returns>
    public Task<BudgetSpendRule?> RuleAsync(SpendRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RuleCoreAsync(request, cancellationToken);
    }

    /// <summary>Evaluates a request without enforcing it.</summary>
    /// <param name="request">The request.</param>
    /// <param name="record">Whether a warning, block or override is logged (saved by the caller).</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decision.</returns>
    public Task<SpendDecision> EvaluateAsync(SpendRequest request, bool record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return EvaluateCoreAsync(request, record, cancellationToken);
    }

    /// <summary>Evaluates and enforces a request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decision.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The operation is refused.</exception>
    public async Task<SpendDecision> EnforceAsync(SpendRequest request, CancellationToken cancellationToken)
    {
        var decision = await EvaluateAsync(request, record: true, cancellationToken).ConfigureAwait(false);
        return string.Equals(decision.Outcome, BudgetSpendOutcomes.Blocked, StringComparison.Ordinal)
            ? throw BudgetErrors.SpendBlocked(
                BudgetNumbers.Amount(decision.Availability.Available),
                BudgetNumbers.Amount(decision.Requested),
                decision.Availability.Currency)
            : decision;
    }

    /// <summary>A document got its commitment: the override that let it through is used up.</summary>
    /// <param name="commitment">The new commitment.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task SettleAsync(BudgetCommitment commitment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(commitment);
        return SettleCoreAsync(commitment, cancellationToken);
    }

    private static bool Applies(BudgetSpendRule rule, SpendRequest request) =>
        Has(rule.DocumentTypes, request.SourceType) && Has(rule.Stages, request.Stage) && InScope(rule, request);

    private static bool InScope(BudgetSpendRule rule, SpendRequest request) =>
        Includes(rule.AccountId, request.AccountId) && Includes(rule.CostCenterId, request.CostCenterId) && Includes(rule.ProjectId, request.ProjectId);

    private static bool Includes(Guid? wanted, Guid? actual) => wanted is null || wanted == actual;

    private static bool Has(string list, string value) => list.Split(',').Contains(value, StringComparer.Ordinal);

    private static int Specificity(BudgetSpendRule rule) =>
        (rule.AccountId is null ? 0 : 1) + (rule.CostCenterId is null ? 0 : 1) + (rule.ProjectId is null ? 0 : 1);

    private static int Strictness(string mode) => BudgetSpendModes.All.ToList().IndexOf(mode);

    private static decimal Shortfall(SpendAvailability figures, decimal requested, decimal threshold, bool enforceWithoutBudget)
    {
        if (!figures.HasBudget)
        {
            return enforceWithoutBudget ? requested : 0m;
        }

        var limit = BudgetNumbers.Round(figures.Budget * threshold / 100m, 2);
        return Math.Max(0m, figures.Actual + figures.Committed + requested - limit);
    }

    private async Task<BudgetSpendRule?> RuleCoreAsync(SpendRequest request, CancellationToken cancellationToken)
    {
        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        return active
            .Where(r => Applies(r, request))
            .OrderByDescending(Specificity)
            .ThenByDescending(r => r.Priority)
            .ThenByDescending(r => Strictness(r.Mode))
            .FirstOrDefault();
    }

    private async Task<SpendDecision> EvaluateCoreAsync(SpendRequest request, bool record, CancellationToken cancellationToken)
    {
        var rule = await RuleAsync(request, cancellationToken).ConfigureAwait(false);
        var uncontrolled = rule is null || string.Equals(rule.Mode, BudgetSpendModes.Allow, StringComparison.Ordinal);

        // Nothing to enforce: the ledger is read only when the caller wants the figures.
        if (uncontrolled && record)
        {
            var unchecked_ = new SpendAvailability(VersionId: null, request.Date.Year, HasBudget: false, string.Empty, Budget: 0m, Actual: 0m, Committed: 0m);
            return new SpendDecision(BudgetSpendOutcomes.Ok, unchecked_, request.Amount, Shortfall: 0m, rule?.Id, rule?.Mode, OverrideId: null);
        }

        var figures = await availability.ForAsync(request, cancellationToken).ConfigureAwait(false);
        var shortfall = uncontrolled ? 0m : Shortfall(figures, request.Amount, rule!.ThresholdPercent, rule.EnforceWithoutBudget);
        if (shortfall <= 0m)
        {
            return new SpendDecision(BudgetSpendOutcomes.Ok, figures, request.Amount, Shortfall: 0m, rule?.Id, rule?.Mode, OverrideId: null);
        }

        var lifted = string.Equals(rule!.Mode, BudgetSpendModes.HardBlock, StringComparison.Ordinal)
            ? await coverage.FindAsync(request, shortfall, cancellationToken).ConfigureAwait(false)
            : null;
        var outcome = BudgetSpendOutcomes.Blocked;
        if (string.Equals(rule.Mode, BudgetSpendModes.Warning, StringComparison.Ordinal))
        {
            outcome = BudgetSpendOutcomes.Warning;
        }
        else if (lifted is not null)
        {
            outcome = BudgetSpendOutcomes.Overridden;
        }

        var decision = new SpendDecision(outcome, figures, request.Amount, shortfall, rule.Id, rule.Mode, lifted?.Id);
        return record ? decision with { CheckId = await LogAsync(request, decision, cancellationToken).ConfigureAwait(false) } : decision;
    }

    private async Task SettleCoreAsync(BudgetCommitment commitment, CancellationToken cancellationToken)
    {
        var request = new SpendRequest
        {
            SourceType = commitment.SourceType,
            SourceId = commitment.SourceId,
            SourceNumber = commitment.SourceNumber,
            Stage = BudgetSpendStages.Approve,
            Amount = 0m,
            AccountId = commitment.AccountId,
            CostCenterId = commitment.CostCenterId,
            ProjectId = commitment.ProjectId,
            Date = commitment.CommitmentDate,
        };
        var rule = await RuleAsync(request, cancellationToken).ConfigureAwait(false)
            ?? await RuleAsync(request with { Stage = BudgetSpendStages.Submit }, cancellationToken).ConfigureAwait(false);
        if (rule is null || !string.Equals(rule.Mode, BudgetSpendModes.HardBlock, StringComparison.Ordinal))
        {
            return;
        }

        // The commitment of the document is part of the figures here, so it must not be excluded.
        var figures = await availability.ForAsync(request with { SourceId = null }, cancellationToken).ConfigureAwait(false);
        var overrun = Math.Min(Shortfall(figures, 0m, rule.ThresholdPercent, enforceWithoutBudget: false), commitment.OpenAmount);
        if (overrun <= 0m)
        {
            return;
        }

        if (await coverage.FindAsync(request, overrun, cancellationToken).ConfigureAwait(false) is { } used)
        {
            await coverage.ConsumeAsync(used, overrun, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<Guid> LogAsync(SpendRequest request, SpendDecision decision, CancellationToken cancellationToken)
    {
        var figures = decision.Availability;
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["available"] = BudgetNumbers.Amount(figures.Available),
            ["requested"] = BudgetNumbers.Amount(request.Amount),
            ["currency"] = figures.Currency,
        };
        var message = await translator.TranslateAsync("budgetingApi.spend." + decision.Outcome, locale: null, values, cancellationToken).ConfigureAwait(false)
            ?? string.Create(CultureInfo.InvariantCulture, $"Budget {decision.Outcome}: available {figures.Available:F2}, requested {request.Amount:F2} {figures.Currency}.");
        var check = new BudgetSpendCheck
        {
            SourceType = request.SourceType,
            SourceId = request.SourceId,
            SourceNumber = request.SourceNumber,
            Stage = request.Stage,
            Outcome = decision.Outcome,
            RuleId = decision.RuleId,
            OverrideId = decision.OverrideId,
            AccountId = request.AccountId,
            CostCenterId = request.CostCenterId,
            ProjectId = request.ProjectId,
            FiscalYear = figures.FiscalYear,
            BudgetAmount = figures.Budget,
            ActualAmount = figures.Actual,
            CommittedAmount = figures.Committed,
            RequestedAmount = request.Amount,
            AvailableAmount = figures.Available,
            ProjectedPercent = figures.Budget > 0m ? BudgetNumbers.Round((figures.Actual + figures.Committed + request.Amount) / figures.Budget * 100m, 2) : null,
            UserId = currentUser.UserId,
            Message = message,
        };
        await checks.AddAsync(check, cancellationToken).ConfigureAwait(false);
        return check.Id;
    }
}
