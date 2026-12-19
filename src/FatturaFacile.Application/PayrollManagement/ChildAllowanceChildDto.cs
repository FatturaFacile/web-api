// <copyright file="ChildAllowanceChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A child in the child allowance overview of a month.</summary>
public sealed record ChildAllowanceChildDto
{
    /// <summary>Gets the child.</summary>
    public Guid ChildId { get; init; }

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Gets the last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Gets the date of birth.</summary>
    public DateOnly DateOfBirth { get; init; }

    /// <summary>Gets the age in full years on the first day of the month.</summary>
    public int Age { get; init; }

    /// <summary>Gets the allowance the child gives right to: "child", "education" or "none".</summary>
    public string Category { get; init; } = ChildAllowanceCategories.None;

    /// <summary>Gets the monthly amount with two decimals, none when the canton has no rate.</summary>
    public string? MonthlyAmount { get; init; }
}
