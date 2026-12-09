// <copyright file="RecordDailyCheckCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Records the signed opening check of a day.
/// </summary>
public sealed record RecordDailyCheckCommand : ICommand<DailyCheckDto>, ITransactionalRequest
{
    /// <summary>Gets the day.</summary>
    public DateOnly? CheckDate { get; init; }

    /// <summary>Gets who checked.</summary>
    public string? CheckedByName { get; init; }

    /// <summary>Gets the points.</summary>
    public IReadOnlyList<DailyCheckItemInput>? Items { get; init; }

    /// <summary>Gets the signature image.</summary>
    public string? Signature { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
