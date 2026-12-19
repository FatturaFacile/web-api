// <copyright file="CalculateMonthlyAccrualsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Accrues the leave of a month for the employees and policies of the company; a month that was accrued is not accrued twice.</summary>
public sealed record CalculateMonthlyAccrualsCommand : ICommand<LmAccrualRunDto>, ITransactionalRequest
{
    /// <summary>Gets the fiscal year.</summary>
    public int? FiscalYear { get; init; }

    /// <summary>Gets the month, 1 to 12.</summary>
    public int? Month { get; init; }

    /// <summary>Gets the only employee to accrue, or null for all of them.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the only country to accrue, or null for each employee's own.</summary>
    public string? Country { get; init; }
}
