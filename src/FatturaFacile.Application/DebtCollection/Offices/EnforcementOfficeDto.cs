// <copyright file="EnforcementOfficeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>A Swiss debt enforcement office.</summary>
public sealed record EnforcementOfficeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the first postal code of the range it covers.</summary>
    public string? PostalCodeFrom { get; init; }

    /// <summary>Gets the last postal code of the range it covers.</summary>
    public string? PostalCodeTo { get; init; }

    /// <summary>Gets the street address.</summary>
    public string? Address { get; init; }

    /// <summary>Gets the postal code of the office.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public string? Email { get; init; }
}
