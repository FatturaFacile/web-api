// <copyright file="FrontierCertificateMunicipalityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The municipality of residence in the remarks of a salary certificate.</summary>
public sealed record FrontierCertificateMunicipalityDto
{
    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the ISTAT code.</summary>
    public string IstatCode { get; init; } = string.Empty;
}
