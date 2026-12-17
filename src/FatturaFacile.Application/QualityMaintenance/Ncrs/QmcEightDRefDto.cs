// <copyright file="QmcEightDRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>An 8D report as listed on a non-conformity.</summary>
public sealed record QmcEightDRefDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the discipline the report is at.</summary>
    public int CurrentDiscipline { get; init; }
}
