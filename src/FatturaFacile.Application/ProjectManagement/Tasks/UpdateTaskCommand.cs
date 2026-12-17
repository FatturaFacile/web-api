// <copyright file="UpdateTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Changes a task.</summary>
public sealed record UpdateTaskCommand : TaskFields, ICommand<TaskDto>, ITransactionalRequest
{
    /// <summary>Gets the task.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the actual start.</summary>
    public Optional<DateOnly?> ActualStartDate { get; init; }

    /// <summary>Gets the actual end.</summary>
    public Optional<DateOnly?> ActualEndDate { get; init; }

    /// <summary>Gets the progress.</summary>
    public Optional<decimal?> ProgressPercentage { get; init; }
}
