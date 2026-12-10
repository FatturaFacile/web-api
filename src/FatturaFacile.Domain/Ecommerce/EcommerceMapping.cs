// <copyright file="EcommerceMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ecommerce;

/// <summary>
/// Links a record of the ERP to the record of a shop (table "ecommerce_mappings").
/// </summary>
/// <param name="channelId">The channel.</param>
/// <param name="entityType">The kind of record, see <see cref="EcommerceEntityTypes"/>.</param>
/// <param name="localId">The record of the ERP.</param>
/// <param name="remoteId">The record of the shop.</param>
public sealed class EcommerceMapping(Guid channelId, string entityType, Guid localId, string remoteId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest entity type.</summary>
    public const int EntityTypeMaxLength = 20;

    /// <summary>Longest remote identifier.</summary>
    public const int RemoteIdMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the channel.</summary>
    public Guid ChannelId { get; } = channelId;

    /// <summary>Gets the kind of record.</summary>
    public string EntityType { get; } = CatalogText.Required(entityType, EntityTypeMaxLength, nameof(entityType));

    /// <summary>Gets or sets the record of the ERP.</summary>
    public Guid LocalId { get; set; } = localId;

    /// <summary>Gets the record of the shop.</summary>
    public string RemoteId { get; } = CatalogText.Required(remoteId, RemoteIdMaxLength, nameof(remoteId));

    /// <summary>Gets or sets the SKU of the remote record.</summary>
    public string? RemoteSku { get; set; }

    /// <summary>Gets or sets the platform specific data, as a JSON object.</summary>
    public string? ExtraDataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
