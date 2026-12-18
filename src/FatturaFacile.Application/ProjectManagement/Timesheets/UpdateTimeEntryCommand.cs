// <copyright file="UpdateTimeEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Corrects a draft or rejected entry.</summary>
public sealed record UpdateTimeEntryCommand : ICommand<TimeEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the entry.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the changed fields.</summary>
    public TimeEntryFields Fields { get; init; } = new();
}
