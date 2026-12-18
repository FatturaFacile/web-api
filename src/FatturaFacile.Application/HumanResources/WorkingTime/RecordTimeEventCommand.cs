// <copyright file="RecordTimeEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>
/// Records a clock event. Without an employee or an instant, or for the own user, the employee clocks now; otherwise a
/// manager enters the event for the past or for another employee, with a reason.
/// </summary>
public sealed record RecordTimeEventCommand : ICommand<ClockEventDto>, ITransactionalRequest
{
    /// <summary>Gets the user the event belongs to.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> EventType { get; init; }

    /// <summary>Gets the source.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the instant, in local time or with an offset.</summary>
    public Optional<string?> OccurredAt { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }

    /// <summary>Gets the work location.</summary>
    public Optional<string?> WorkLocation { get; init; }

    /// <summary>Gets the note on the work location.</summary>
    public Optional<string?> WorkLocationNote { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
