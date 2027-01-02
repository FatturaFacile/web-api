// <copyright file="OrderAttachmentShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A technical file of a purchase order shared with its supplier.</summary>
public sealed class OrderAttachmentShare : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the purchase order.</summary>
    public Guid PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the order line; empty for the whole order.</summary>
    public Guid? PurchaseOrderLineId { get; set; }

    /// <summary>Gets or sets the kind: drawing, specification, certificate or other.</summary>
    public string Kind { get; set; } = "other";

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the media type.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the size in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets where the file is stored.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets who shared it.</summary>
    public Guid? SharedBy { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
