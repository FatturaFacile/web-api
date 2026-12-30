// <copyright file="CustomsServiceDiscount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>The discount of a customer on a service type ("customs_service_discounts").</summary>
public sealed class CustomsServiceDiscount : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the type of service.</summary>
    public string ServiceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the discount in percent.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
