// <copyright file="AssignTrainingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Assigns a training course to an employee.</summary>
public sealed record AssignTrainingCommand : ICommand<TrainingRecordDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the course.</summary>
    public Optional<Guid?> CourseId { get; init; }

    /// <summary>Gets the day the course is scheduled (14 days from now when left out).</summary>
    public Optional<DateOnly?> ScheduledDate { get; init; }

    /// <summary>Gets the cost to charge instead of the cost of the course.</summary>
    public Optional<decimal?> OverrideCost { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
