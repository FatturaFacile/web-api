// <copyright file="SpendAvailability.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Budget of a scope over a fiscal year against what was spent and committed.</summary>
/// <param name="VersionId">The governing version, when there is one.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="HasBudget">Whether the scope has budget lines.</param>
/// <param name="Currency">The currency of the budget.</param>
/// <param name="Budget">The budget.</param>
/// <param name="Actual">The posted costs.</param>
/// <param name="Committed">The open commitments.</param>
public sealed record SpendAvailability(Guid? VersionId, int FiscalYear, bool HasBudget, string Currency, decimal Budget, decimal Actual, decimal Committed)
{
    /// <summary>Gets what is left.</summary>
    public decimal Available => Budget - Actual - Committed;

    /// <summary>Gets actual plus commitments as a percentage of the budget; null without budget.</summary>
    public decimal? UtilizationPercent => Budget <= 0m ? null : Math.Round((Actual + Committed) / Budget * 100m, 2, MidpointRounding.AwayFromZero);
}
