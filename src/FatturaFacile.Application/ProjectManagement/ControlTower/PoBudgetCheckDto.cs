// <copyright file="PoBudgetCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>The outcome of a purchase order budget check.</summary>
public sealed record PoBudgetCheckDto
{
    /// <summary>Gets a value indicating whether the order fits the budget.</summary>
    public bool Allowed { get; init; }

    /// <summary>Gets the status: approved or blocked_budget_overrun.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the authorized budget.</summary>
    public decimal AuthorizedBudget { get; init; }

    /// <summary>Gets the budget with the tolerance.</summary>
    public decimal ToleranceLimit { get; init; }

    /// <summary>Gets the exposure before the order.</summary>
    public decimal CurrentExposure { get; init; }

    /// <summary>Gets the exposure with the order.</summary>
    public decimal ProjectedExposure { get; init; }

    /// <summary>Gets the amount over the tolerance limit.</summary>
    public decimal OverrunAmount { get; init; }

    /// <summary>Gets the derogation request opened for the overrun.</summary>
    public Guid? DerogationId { get; init; }
}
