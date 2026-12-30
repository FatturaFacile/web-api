// <copyright file="IntercompanyCompanyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>A company of an intercompany operation.</summary>
public sealed record IntercompanyCompanyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the legal name.</summary>
    public string LegalName { get; init; } = string.Empty;
}
