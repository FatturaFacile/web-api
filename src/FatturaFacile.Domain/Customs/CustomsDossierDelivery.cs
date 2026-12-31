// <copyright file="CustomsDossierDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>One part of a split delivery ("customs_dossier_deliveries").</summary>
public sealed class CustomsDossierDelivery : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; set; }

    /// <summary>Gets or sets the packages delivered.</summary>
    public int Packages { get; set; }

    /// <summary>Gets or sets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; set; }

    /// <summary>Gets or sets the day of the delivery.</summary>
    public DateOnly? DeliveredOn { get; set; }

    /// <summary>Gets or sets who received the goods.</summary>
    public string? Recipient { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
