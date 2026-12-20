// <copyright file="SwissdecReadinessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Whether the data of a year is complete enough for the salary declaration.</summary>
public sealed record SwissdecReadinessDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the version of the declaration.</summary>
    public string Version { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether every check passed.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets a value indicating whether the software is Swissdec certified (always false).</summary>
    public bool Certified { get; init; }

    /// <summary>Gets the checks.</summary>
    public IReadOnlyList<SwissdecCheckDto> Checks { get; init; } = [];
}
