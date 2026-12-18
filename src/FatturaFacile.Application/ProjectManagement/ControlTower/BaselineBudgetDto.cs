// <copyright file="BaselineBudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>A version of the baseline budget of a project.</summary>
public sealed record BaselineBudgetDto
{
    /// <summary>Gets the budget.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the version.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets the contracted revenue.</summary>
    [FixedScaleDecimal(4)]
    public decimal ContractedRevenueAmount { get; init; }

    /// <summary>Gets the target gross margin in percent.</summary>
    [FixedScaleDecimal(4)]
    public decimal TargetGrossMarginPct { get; init; }

    /// <summary>Gets the tolerance over the budget in percent.</summary>
    [FixedScaleDecimal(4)]
    public decimal TolerancePct { get; init; }

    /// <summary>Gets the work in progress method.</summary>
    public string WipMethod { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the version was locked.</summary>
    public DateTime? LockedAt { get; init; }

    /// <summary>Gets who created it.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Builds the answer of a budget.</summary>
    /// <param name="budget">The budget.</param>
    /// <returns>The answer.</returns>
    public static BaselineBudgetDto From(PrjBaselineBudget budget)
    {
        ArgumentNullException.ThrowIfNull(budget);
        return new BaselineBudgetDto
        {
            Id = budget.Id,
            ProjectId = budget.ProjectId,
            VersionNumber = budget.VersionNumber,
            ContractedRevenueAmount = budget.ContractedRevenueAmount,
            TargetGrossMarginPct = budget.TargetGrossMarginPct,
            TolerancePct = budget.TolerancePct,
            WipMethod = budget.WipMethod,
            Status = budget.Status,
            LockedAt = budget.LockedAt,
            CreatedBy = budget.AuthorUserId,
        };
    }
}
