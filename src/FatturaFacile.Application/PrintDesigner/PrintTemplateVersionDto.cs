// <copyright file="PrintTemplateVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>An entry of the version history of a template.</summary>
public sealed record PrintTemplateVersionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number of the version.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets what changed.</summary>
    public string? ChangeSummary { get; init; }

    /// <summary>Gets who saved the version.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets when the version was saved.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the elements added, removed and changed since the previous version.</summary>
    public PrintLayoutDiffCounts Diff { get; init; } = new(Added: 0, Removed: 0, Changed: 0);
}
