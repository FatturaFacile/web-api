// <copyright file="RejectEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Rejects an entry; the whole week goes back to the employee.</summary>
public sealed record RejectEntryCommand : ICommand<TimesheetPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the entry.</summary>
    public Guid EntryId { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
