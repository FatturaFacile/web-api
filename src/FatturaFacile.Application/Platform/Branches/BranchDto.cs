// <copyright file="BranchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Branches;

/// <summary>
/// A branch location of the active tenant.
/// </summary>
public sealed record BranchDto
{
    /// <summary>
    /// Gets the branch identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the company of the branch, when any.
    /// </summary>
    public Guid? CompanyId { get; init; }

    /// <summary>
    /// Gets the branch code.
    /// </summary>
    public string BranchCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the persisted branch type code, for example "Headquarters_SedeLegale".
    /// </summary>
    public string BranchType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Swiss canton code, when applicable.
    /// </summary>
    public string? CantonCode { get; init; }

    /// <summary>
    /// Gets the default document language.
    /// </summary>
    public string DefaultLanguage { get; init; } = string.Empty;

    /// <summary>
    /// Gets the city.
    /// </summary>
    public string? AddressCity { get; init; }

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country of the address.
    /// </summary>
    public string AddressCountry { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the branch is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets a value indicating whether the branch is the headquarters.
    /// </summary>
    public bool IsHeadquarters { get; init; }
}
