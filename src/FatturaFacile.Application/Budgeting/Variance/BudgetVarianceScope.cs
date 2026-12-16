// <copyright file="BudgetVarianceScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Narrows a report to an account, a cost center or a project.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
public sealed record BudgetVarianceScope(Guid? AccountId = null, Guid? CostCenterId = null, Guid? ProjectId = null)
{
    /// <summary>Whether a combination falls inside the scope.</summary>
    /// <param name="key">The combination.</param>
    /// <returns>True when it matches.</returns>
    public bool Matches(BudgetLineKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Accepts(AccountId, key.AccountId) && Accepts(CostCenterId, key.CostCenterId) && Accepts(ProjectId, key.ProjectId);
    }

    private static bool Accepts(Guid? wanted, Guid? actual) => wanted is null || wanted == actual;
}
