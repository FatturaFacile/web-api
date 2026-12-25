// <copyright file="IntercompanyPartyLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A party link.
/// </summary>
public sealed record IntercompanyPartyLinkDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the entity holding the contact.</summary>
    public Guid EntityTenantId { get; init; }

    /// <summary>Gets the entity the contact stands for.</summary>
    public Guid CounterpartyTenantId { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the name of the entity.</summary>
    public string? EntityName { get; init; }

    /// <summary>Gets the name of the counterparty.</summary>
    public string? CounterpartyName { get; init; }
}
