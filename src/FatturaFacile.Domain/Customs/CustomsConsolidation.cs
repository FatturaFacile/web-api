// <copyright file="CustomsConsolidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A groupage: dossiers travelling on one carrier and sharing its freight cost ("customs_consolidations").</summary>
public sealed class CustomsConsolidation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reference, unique in the company.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, see <see cref="CustomsConsolidationStatuses"/>.</summary>
    public string Status { get; set; } = CustomsConsolidationStatuses.Open;

    /// <summary>Gets or sets the carrier.</summary>
    public string? CarrierName { get; set; }

    /// <summary>Gets or sets the day of departure.</summary>
    public DateOnly? DepartureOn { get; set; }

    /// <summary>Gets or sets the freight to share out.</summary>
    public decimal FreightCost { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency of the freight.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets when the freight was shared out.</summary>
    public DateTime? AllocatedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
