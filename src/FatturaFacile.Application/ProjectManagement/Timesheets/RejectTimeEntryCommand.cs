// <copyright file="RejectTimeEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Sends one submitted entry back to its author.</summary>
public sealed record RejectTimeEntryCommand : ICommand<TimeEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the entry.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
