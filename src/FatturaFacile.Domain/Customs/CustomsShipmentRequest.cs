// <copyright file="CustomsShipmentRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A shipment asked for by a customer through the portal ("customs_shipment_requests").</summary>
public sealed class CustomsShipmentRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the status, see <see cref="CustomsShipmentStatuses"/>.</summary>
    public string Status { get; set; } = CustomsShipmentStatuses.Pending;

    /// <summary>Gets or sets the type of service.</summary>
    public string ServiceType { get; set; } = string.Empty;

    /// <summary>Gets or sets "import", "export" or "transit".</summary>
    public string Direction { get; set; } = CustomsDeclarationTypes.Import;

    /// <summary>Gets or sets the country of origin.</summary>
    public string OriginCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of destination.</summary>
    public string DestinationCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; set; }

    /// <summary>Gets or sets the volume in cubic metres.</summary>
    public decimal VolumeM3 { get; set; }

    /// <summary>Gets or sets the number of packages.</summary>
    public int Packages { get; set; }

    /// <summary>Gets or sets the day of the pick-up.</summary>
    public DateOnly? PickupOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the dossier the request became.</summary>
    public Guid? DossierId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
