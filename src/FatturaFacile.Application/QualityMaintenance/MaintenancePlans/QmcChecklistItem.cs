// <copyright file="QmcChecklistItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>A step of the checklist of a plan.</summary>
public sealed record QmcChecklistItem
{
    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the step is mandatory.</summary>
    public bool Required { get; init; } = true;

    /// <summary>Gets the position.</summary>
    public int Sort { get; init; }
}
