// <copyright file="ImportTimePunchesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>
/// Takes punches from any reader. Sending a batch twice changes nothing: a punch is known by its reader and its external
/// identifier. Punches keep their real time and go to the history; a punch of type Meal becomes a meal booking.
/// </summary>
public sealed record ImportTimePunchesCommand : ICommand<PunchImportResultDto>, ITransactionalRequest
{
    /// <summary>Gets the reader.</summary>
    public Optional<string?> ReaderId { get; init; }

    /// <summary>Gets the source: badge (default terminal).</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the punches.</summary>
    public Optional<IReadOnlyList<PunchInput>?> Punches { get; init; }
}
