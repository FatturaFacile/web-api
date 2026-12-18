// <copyright file="SubmitTimesheetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Records the hours of an employee on a day: their labour cost is worked out from the hourly cost of the employee.</summary>
public sealed record SubmitTimesheetCommand : ICommand<TimesheetDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the day worked.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the regular hours.</summary>
    public Optional<decimal?> RegularHours { get; init; }

    /// <summary>Gets the overtime hours.</summary>
    public Optional<decimal?> OvertimeHours { get; init; }

    /// <summary>Gets the hours that can be billed (the total hours when missing or zero).</summary>
    public Optional<decimal?> BillableHours { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the task.</summary>
    public Optional<Guid?> TaskId { get; init; }

    /// <summary>Gets the cost center (the one of the employee when missing).</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets what was worked on.</summary>
    public Optional<string?> Description { get; init; }
}
