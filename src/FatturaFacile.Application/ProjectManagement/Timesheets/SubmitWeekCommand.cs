// <copyright file="SubmitWeekCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Sends the week of the caller for approval.</summary>
public sealed record SubmitWeekCommand : ICommand<TimesheetPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the ISO week.</summary>
    public Optional<string?> WeekIso { get; init; }

    /// <summary>Gets whether a difference with the attendance is confirmed.</summary>
    public Optional<bool?> AcknowledgeDiscrepancy { get; init; }

    /// <summary>Gets the explanation.</summary>
    public Optional<string?> DiscrepancyNote { get; init; }
}
