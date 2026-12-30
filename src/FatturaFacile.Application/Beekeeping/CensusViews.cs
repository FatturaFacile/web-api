// <copyright file="CensusViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Builds the views of the census declarations.
/// </summary>
public static class CensusViews
{
    /// <summary>Reads the snapshot of a declaration.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The figures per apiary.</returns>
    public static IReadOnlyList<CensusApiaryDto> Snapshot(CensusDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        return JsonSerializer.Deserialize<List<CensusApiaryDto>>(declaration.SnapshotJson) ?? [];
    }

    /// <summary>Builds the view of a declaration.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The view.</returns>
    public static CensusDeclarationDto Create(CensusDeclaration declaration, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        return new CensusDeclarationDto(
            declaration.Id,
            declaration.CensusYear,
            declaration.Country,
            declaration.Status,
            declaration.WindowStart,
            declaration.WindowEnd,
            declaration.TotalHives,
            declaration.TotalNuclei,
            Snapshot(declaration),
            declaration.GeneratedAt,
            declaration.SubmittedAt,
            declaration.SubmissionReference,
            declaration.WindowStart <= today && today <= declaration.WindowEnd);
    }
}
