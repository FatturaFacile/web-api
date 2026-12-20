// <copyright file="SwissdecStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The Swissdec certification status of the payroll.</summary>
public sealed record SwissdecStatusDto
{
    /// <summary>Gets a value indicating whether the payroll is Swissdec certified.</summary>
    public bool Certified { get; init; }

    /// <summary>Gets what the payroll does with the declaration: it only records it.</summary>
    public string Mode { get; init; } = string.Empty;

    /// <summary>Gets the versions of the declaration that can be built.</summary>
    public IReadOnlyList<string> SupportedVersions { get; init; } = [];

    /// <summary>Gets the explanation for the user.</summary>
    public string Message { get; init; } = string.Empty;
}
