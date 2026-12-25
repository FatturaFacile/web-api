// <copyright file="CompanyMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The access of a user to a company.</summary>
public sealed record CompanyMemberDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the extra permissions.</summary>
    public IReadOnlyList<string> Permissions { get; init; } = [];
}
