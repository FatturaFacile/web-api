// <copyright file="LogTimeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Logs hours on a project, for the caller or, managers only, for another member.</summary>
public sealed record LogTimeCommand : ICommand<TimeEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the person, the caller when empty.</summary>
    public Optional<Guid?> UserId { get; init; }

    /// <summary>Gets the fields.</summary>
    public TimeEntryFields Fields { get; init; } = new();

    /// <summary>Gets a value indicating whether to submit at once.</summary>
    public Optional<bool?> Submit { get; init; }
}
