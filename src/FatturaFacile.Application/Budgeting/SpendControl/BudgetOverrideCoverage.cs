// <copyright file="BudgetOverrideCoverage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Finds and uses the approved overrides.</summary>
/// <param name="overrides">The overrides.</param>
/// <param name="audit">The audit.</param>
/// <param name="clock">The clock.</param>
public sealed class BudgetOverrideCoverage(IRepository<BudgetOverride> overrides, BudgetAuditTrail audit, IDateTimeProvider clock)
{
    /// <summary>Gets the approved, unexpired override that covers a shortfall: the one of the document first, then an allowance.</summary>
    /// <param name="request">The request.</param>
    /// <param name="shortfall">The excess to cover.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The override, or null.</returns>
    public Task<BudgetOverride?> FindAsync(SpendRequest request, decimal shortfall, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return FindCoreAsync(request, shortfall, cancellationToken);
    }

    /// <summary>Uses an override: a document override whole, an allowance by the amount over the budget.</summary>
    /// <param name="value">The override.</param>
    /// <param name="amount">The amount over the budget.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task ConsumeAsync(BudgetOverride value, decimal amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(value);
        return ConsumeCoreAsync(value, amount, cancellationToken);
    }

    private static bool Covers(BudgetOverride value, SpendRequest request) =>
        string.Equals(value.Scope, BudgetOverrideScopes.Document, StringComparison.Ordinal) ? CoversDocument(value, request) : CoversAllowance(value, request);

    private static bool CoversDocument(BudgetOverride value, SpendRequest request) =>
        string.Equals(value.SourceType, request.SourceType, StringComparison.Ordinal) && value.SourceId == request.SourceId;

    private static bool CoversAllowance(BudgetOverride value, SpendRequest request) =>
        Includes(value.AccountId, request.AccountId) && Includes(value.CostCenterId, request.CostCenterId) && Includes(value.ProjectId, request.ProjectId);

    private static bool Includes(Guid? wanted, Guid? actual) => wanted is null || wanted == actual;

    private async Task<BudgetOverride?> FindCoreAsync(SpendRequest request, decimal shortfall, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var approved = await overrides.ListAsync(o => o.Status == BudgetOverrideStatuses.Approved, cancellationToken).ConfigureAwait(false);
        return approved
            .Where(o => !(o.ValidUntil < today) && o.RemainingAmount >= shortfall && Covers(o, request))
            .OrderByDescending(o => o.Scope, StringComparer.Ordinal)
            .ThenBy(o => o.CreatedAt)
            .FirstOrDefault();
    }

    private Task ConsumeCoreAsync(BudgetOverride value, decimal amount, CancellationToken cancellationToken)
    {
        var document = string.Equals(value.Scope, BudgetOverrideScopes.Document, StringComparison.Ordinal);
        value.ConsumedAmount = document ? value.ApprovedAmount ?? 0m : value.ConsumedAmount + amount;
        value.Status = document || value.RemainingAmount <= 0m ? BudgetOverrideStatuses.Consumed : BudgetOverrideStatuses.Approved;
        overrides.Update(value);
        return audit.RecordSubjectAsync(
            BudgetAuditSubjects.Override,
            value.Id,
            "consume",
            new BudgetAuditDetails
            {
                FromStatus = BudgetOverrideStatuses.Approved,
                ToStatus = value.Status,
                Payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = BudgetNumbers.Amount(amount) },
            },
            cancellationToken);
    }
}
