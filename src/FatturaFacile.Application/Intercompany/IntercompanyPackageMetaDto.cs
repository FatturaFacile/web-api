// <copyright file="IntercompanyPackageMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// What a package is about.
/// </summary>
public sealed record IntercompanyPackageMetaDto
{
    /// <summary>Gets the standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the version of the run.</summary>
    public int RunVersion { get; init; }

    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the start of the period.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the status of the run.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }
}
