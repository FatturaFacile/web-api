// <copyright file="HealthExpenseSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The Tessera Sanitaria settings. The fiscal code of the owner is never returned.</summary>
public sealed record HealthExpenseSettingDto
{
    /// <summary>Gets a value indicating whether documents can be flagged.</summary>
    public bool IsEnabled { get; init; }

    /// <summary>Gets the kind of subject.</summary>
    public string SubjectType { get; init; } = string.Empty;

    /// <summary>Gets the region code.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets the local health authority code.</summary>
    public string? AslCode { get; init; }

    /// <summary>Gets the structure code.</summary>
    public string? SsaCode { get; init; }
}
