// <copyright file="ValidateTimesheetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Acknowledges a day with findings so the month can be closed.</summary>
public sealed record ValidateTimesheetCommand : ICommand<AttTimesheetDto>, ITransactionalRequest
{
    /// <summary>Gets the timesheet.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
