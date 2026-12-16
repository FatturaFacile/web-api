// <copyright file="BudgetGridRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>One row of the grid.</summary>
public sealed record BudgetGridRowDto
{
    /// <summary>Gets the stable key of the combination.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the account code.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the account name.</summary>
    public string? AccountName { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the cost center code.</summary>
    public string? CostCenterCode { get; init; }

    /// <summary>Gets the cost center name.</summary>
    public string? CostCenterName { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the project code.</summary>
    public string? ProjectCode { get; init; }

    /// <summary>Gets the project name.</summary>
    public string? ProjectName { get; init; }

    /// <summary>Gets the cells by column number.</summary>
    public IReadOnlyDictionary<int, BudgetGridCellDto> Cells { get; init; } = new Dictionary<int, BudgetGridCellDto>();

    /// <summary>Gets the total of the row.</summary>
    public string Total { get; init; } = "0.00";
}
