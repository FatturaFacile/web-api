// <copyright file="BudgetPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>A budget plan.</summary>
public sealed record BudgetPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the type.</summary>
    public string PlanType { get; init; } = string.Empty;

    /// <summary>Gets the version.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets the parent plan.</summary>
    public Guid? ParentPlanId { get; init; }

    /// <summary>Gets the last closed month of a rolling forecast.</summary>
    public int? CutoffMonth { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the approver.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets the approval time.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the lines, when the operation returns them.</summary>
    public IReadOnlyList<BudgetLineDto>? Lines { get; init; }

    /// <summary>Gets the number of lines, when the operation counts them.</summary>
    public int? LinesCount { get; init; }
}
