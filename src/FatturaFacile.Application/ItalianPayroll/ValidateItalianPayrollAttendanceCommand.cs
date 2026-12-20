// <copyright file="ValidateItalianPayrollAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks the attendance of a month and, when it has no errors, marks the month as validated.</summary>
public sealed record ValidateItalianPayrollAttendanceCommand : ICommand<AttendanceValidationReportDto>, ITransactionalRequest
{
    /// <summary>Gets the period.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the fringe benefits of the month.</summary>
    public IReadOnlyList<FringeBenefitInput>? FringeBenefits { get; init; }
}
