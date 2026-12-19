// <copyright file="FrontierBox15Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The remarks of box 15 of a salary certificate on the frontier regime.</summary>
public sealed record FrontierBox15Dto
{
    /// <summary>Gets the regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the teleworking days in Italy over the working days, in percent.</summary>
    public double TeleworkRatioPercent { get; init; }

    /// <summary>Gets the municipality of residence, when it is known.</summary>
    public FrontierCertificateMunicipalityDto? ResidenceMunicipality { get; init; }

    /// <summary>Gets the remark codes the UI translates.</summary>
    public IReadOnlyList<string> Codes { get; init; } = [];
}
