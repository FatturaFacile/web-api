// <copyright file="CloseMonthCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Approves the overtime, splits it between the time bank and the payroll and locks the month for payroll.</summary>
public sealed record CloseMonthCommand : ICommand<AttMonthlyCloseDto>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets the employees to close; every employee with open days when missing.</summary>
    public Optional<IReadOnlyList<Guid>?> EmployeeIds { get; init; }

    /// <summary>Gets the default compensation of the overtime; the time bank when missing.</summary>
    public Optional<string?> DefaultMode { get; init; }

    /// <summary>Gets the compensation chosen for single employees.</summary>
    public IReadOnlyList<AttAllocation> Allocations { get; init; } = [];
}
