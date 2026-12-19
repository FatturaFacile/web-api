// <copyright file="CalculatePayrollMonthCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Calculates the payslips of every employee employed in a month; a run that is only calculated is calculated again.</summary>
public sealed record CalculatePayrollMonthCommand : ICommand<PayrollRunDto>, ITransactionalRequest
{
    /// <summary>Gets the calendar year; the current one when missing.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the month (1-12); the current one when missing.</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets the day the salaries are paid; the last day of the month when missing.</summary>
    public Optional<DateOnly?> PaymentDate { get; init; }
}
