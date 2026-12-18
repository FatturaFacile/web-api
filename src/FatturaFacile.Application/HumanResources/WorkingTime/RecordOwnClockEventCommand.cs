// <copyright file="RecordOwnClockEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>The employee clocks now: entry, break start, break end or exit.</summary>
public sealed record RecordOwnClockEventCommand : ICommand<ClockEventDto>, ITransactionalRequest
{
    /// <summary>Gets the kind.</summary>
    public Optional<string?> EventType { get; init; }

    /// <summary>Gets the source (web when missing).</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }

    /// <summary>Gets the work location.</summary>
    public Optional<string?> WorkLocation { get; init; }

    /// <summary>Gets the note on the work location.</summary>
    public Optional<string?> WorkLocationNote { get; init; }

    /// <summary>Gets the latitude.</summary>
    public Optional<decimal?> GpsLat { get; init; }

    /// <summary>Gets the longitude.</summary>
    public Optional<decimal?> GpsLng { get; init; }
}
