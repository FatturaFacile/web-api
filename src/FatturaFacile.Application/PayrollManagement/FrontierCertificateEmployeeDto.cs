// <copyright file="FrontierCertificateEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The employee of a salary certificate.</summary>
public sealed record FrontierCertificateEmployeeDto
{
    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the date of birth, as yyyy-MM-dd, when it is known.</summary>
    public string? BirthDate { get; init; }

    /// <summary>Gets the Swiss permit type.</summary>
    public string? PermitType { get; init; }

    /// <summary>Gets the name of the municipality of residence.</summary>
    public string? ResidenceMunicipality { get; init; }
}
