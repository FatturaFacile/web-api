// <copyright file="SalesTeam.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales team (table "sales_teams"): a named group of sales representatives that can share a sales target.
/// </summary>
public sealed class SalesTeam : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the team name.
    /// </summary>
    public const int NameMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="SalesTeam"/> class.
    /// </summary>
    /// <param name="name">The team name.</param>
    /// <exception cref="ArgumentException">The name is blank or longer than <see cref="NameMaxLength"/>.</exception>
    public SalesTeam(string name)
    {
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
    }

    private SalesTeam()
    {
        Name = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the team name.
    /// </summary>
    public string Name { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
