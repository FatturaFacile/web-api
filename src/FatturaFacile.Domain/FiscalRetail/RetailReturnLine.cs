// <copyright file="RetailReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The goods given back from one line of a till sale.</summary>
public sealed class RetailReturnLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the return.</summary>
    public Guid RetailReturnId { get; set; }

    /// <summary>Gets or sets the line of the sale.</summary>
    public Guid PosSaleItemId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity given back.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the tax rate.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
