// <copyright file="BorderMunicipalityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>A municipality of the border agreement.</summary>
public sealed record BorderMunicipalityDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ISTAT code.</summary>
    public string IstatCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string MunicipalityName { get; init; } = string.Empty;

    /// <summary>Gets the province.</summary>
    public string ProvinceCode { get; init; } = string.Empty;

    /// <summary>Gets the canton.</summary>
    public string CantonCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is within 20 km.</summary>
    public bool IsWithin20Km { get; init; }

    /// <summary>Gets the list version.</summary>
    public string AgreementListVersion { get; init; } = string.Empty;
}
