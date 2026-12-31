// <copyright file="CollabTag.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Collaboration;

/// <summary>A label shared by the whole company (table "collab_tags").</summary>
public sealed class CollabTag : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name of a tag.</summary>
    public const int NameMaxLength = 60;

    /// <summary>The length of a colour, "#rrggbb".</summary>
    public const int ColorMaxLength = 7;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name, unique in the company.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the colour.</summary>
    public string? Color { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
