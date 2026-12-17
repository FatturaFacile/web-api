// <copyright file="BorderMunicipality.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Italian municipality of the Italy-Switzerland border agreement (global reference data).</summary>
public sealed class BorderMunicipality : BaseEnterpriseEntity
{
    /// <summary>Gets or sets the ISTAT code.</summary>
    public string IstatCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string MunicipalityName { get; set; } = string.Empty;

    /// <summary>Gets or sets the province.</summary>
    public string ProvinceCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the facing canton.</summary>
    public string CantonCode { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the municipality is within 20 km of the border.</summary>
    public bool IsWithin20Km { get; set; } = true;

    /// <summary>Gets or sets the version of the official list.</summary>
    public string AgreementListVersion { get; set; } = "2024";
}
