// <copyright file="CommissionZone.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A commission zone: a country, optionally narrowed to provinces or cantons (table "agc_zones").
/// </summary>
public sealed class CommissionZone : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>Longest name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>Length of a country code.</summary>
    public const int CountryLength = 2;

    /// <summary>Largest number of regions.</summary>
    public const int RegionsMaxCount = 200;

    /// <summary>Longest region code.</summary>
    public const int RegionMaxLength = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="CommissionZone"/> class.
    /// </summary>
    /// <param name="code">The code, unique in the company.</param>
    /// <param name="name">The name.</param>
    public CommissionZone(string code, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Code = code;
        Name = name;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the two-letter country; without country the zone covers everything.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets the province or canton codes; without regions the zone covers its whole country.</summary>
    public IReadOnlyList<string>? Regions { get; set; }

    /// <summary>Gets or sets a value indicating whether the zone is used to match customers.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
