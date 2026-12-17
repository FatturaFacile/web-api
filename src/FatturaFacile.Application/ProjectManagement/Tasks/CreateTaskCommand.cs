// <copyright file="CreateTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Adds a task to the WBS of a project.</summary>
public sealed record CreateTaskCommand : TaskFields, ICommand<TaskDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the number.</summary>
    public string? TaskNumber { get; init; }

    /// <summary>Gets the milestone driver flag.</summary>
    public bool? IsMilestoneDriver { get; init; }
}
