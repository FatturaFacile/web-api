// <copyright file="QmcChecklistInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>A checklist step as sent by the client.</summary>
public sealed record QmcChecklistInput
{
    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets a value indicating whether the step is mandatory.</summary>
    public bool? Required { get; init; }

    /// <summary>Gets the position.</summary>
    public int? Sort { get; init; }
}
