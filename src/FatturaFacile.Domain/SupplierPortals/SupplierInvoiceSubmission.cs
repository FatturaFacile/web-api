// <copyright file="SupplierInvoiceSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>What the supplier sent with an invoice it uploaded on the portal.</summary>
public sealed class SupplierInvoiceSubmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the passive invoice that was registered.</summary>
    public Guid PassiveInvoiceId { get; set; }

    /// <summary>Gets or sets the purchase order the invoice is about.</summary>
    public Guid? PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the shipping notice the invoice is about.</summary>
    public Guid? AsnId { get; set; }

    /// <summary>Gets or sets the format, "pdf" or "xml".</summary>
    public string Format { get; set; } = "pdf";

    /// <summary>Gets or sets the notes of the supplier.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the name of the uploaded file.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets where the uploaded file is kept.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
