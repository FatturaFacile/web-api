// <copyright file="RequisitionBudgetCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The outcome of the budget check of a requisition (Laravel "BudgetCheckResult").
/// </summary>
/// <param name="Currency">The requisition currency.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="EnforcementPolicy">"warning" or "hard_block".</param>
/// <param name="AllocatedBudget">The allocated budget.</param>
/// <param name="ActualSpent">The spent amount.</param>
/// <param name="CommittedAmount">The committed amount.</param>
/// <param name="ResidualAvailable">The residual budget.</param>
/// <param name="RequestedAmount">The requested amount.</param>
/// <param name="ProjectedResidual">The residual budget after the requisition.</param>
/// <param name="IsOverBudget">Whether the requisition exceeds the budget.</param>
/// <param name="OverageAmount">The exceeding amount.</param>
/// <param name="HasConfiguredBudget">Whether a budget exists for the cost centers.</param>
/// <param name="CheckedAt">The check instant.</param>
/// <param name="CostCenters">The figures of each cost center.</param>
public sealed record RequisitionBudgetCheck(
    string Currency,
    int FiscalYear,
    string EnforcementPolicy,
    decimal AllocatedBudget,
    decimal ActualSpent,
    decimal CommittedAmount,
    decimal ResidualAvailable,
    decimal RequestedAmount,
    decimal ProjectedResidual,
    bool IsOverBudget,
    decimal OverageAmount,
    bool HasConfiguredBudget,
    DateTime CheckedAt,
    IReadOnlyList<CostCenterBudgetCheck>? CostCenters = null)
{
    /// <summary>The warning policy.</summary>
    public const string Warning = "warning";

    /// <summary>The hard block policy.</summary>
    public const string HardBlock = "hard_block";

    private static readonly JsonSerializerOptions SnapshotJson = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Gets a value indicating whether the submission must stop.
    /// </summary>
    public bool Blocks => IsOverBudget && string.Equals(EnforcementPolicy, HardBlock, StringComparison.Ordinal);

    /// <summary>
    /// Serializes the check as the snapshot stored on the requisition.
    /// </summary>
    /// <returns>The JSON snapshot.</returns>
    public string ToSnapshot() => JsonSerializer.Serialize(this, SnapshotJson);
}
