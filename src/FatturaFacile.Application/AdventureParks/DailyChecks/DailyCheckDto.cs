// <copyright file="DailyCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// The daily opening check of a day.
/// </summary>
/// <param name="Id">The check.</param>
/// <param name="CheckDate">The day.</param>
/// <param name="CheckedByName">Who checked.</param>
/// <param name="Items">The points.</param>
/// <param name="Outcome">The result.</param>
/// <param name="Signature">The signature image.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When it was recorded.</param>
public sealed record DailyCheckDto(
    Guid Id,
    DateOnly CheckDate,
    string CheckedByName,
    IReadOnlyList<DailyCheckItem> Items,
    string Outcome,
    string? Signature,
    string? Notes,
    DateTime? CreatedAt)
{
    /// <summary>Builds a check.</summary>
    /// <param name="check">The stored check.</param>
    /// <returns>The check.</returns>
    public static DailyCheckDto From(DailyCourseCheck check)
    {
        ArgumentNullException.ThrowIfNull(check);
        return new DailyCheckDto(check.Id, check.CheckDate, check.CheckedByName, check.Items, check.Outcome, check.Signature, check.Notes, check.CreatedAt);
    }
}
