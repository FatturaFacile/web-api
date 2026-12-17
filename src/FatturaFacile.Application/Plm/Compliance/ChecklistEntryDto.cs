// <copyright file="ChecklistEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>A point of the dossier checklist.</summary>
public sealed record ChecklistEntryDto
{
    /// <summary>Gets the point.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the rules it answers.</summary>
    public string Regulation { get; init; } = string.Empty;

    /// <summary>Gets pending or completed.</summary>
    public string Status { get; init; } = string.Empty;
}
