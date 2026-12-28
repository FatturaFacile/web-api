// <copyright file="CompanySiteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>An operational site of a company.</summary>
public sealed record CompanySiteDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string SiteType { get; init; } = string.Empty;

    /// <summary>Gets the street address.</summary>
    public string? AddressLine { get; init; }

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the province.</summary>
    public string? Province { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the profit center.</summary>
    public Guid? ProfitCenterId { get; init; }

    /// <summary>Gets a value indicating whether the site is active.</summary>
    public bool IsActive { get; init; }
}
