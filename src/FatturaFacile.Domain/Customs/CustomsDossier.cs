// <copyright file="CustomsDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A forwarding dossier ("customs_dossiers"); all its amounts are in its currency.</summary>
public sealed class CustomsDossier : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string DossierNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, see <see cref="CustomsDossierStatuses"/>.</summary>
    public string Status { get; set; } = CustomsDossierStatuses.Open;

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid CustomerContactId { get; set; }

    /// <summary>Gets or sets the groupage consolidation.</summary>
    public Guid? ConsolidationId { get; set; }

    /// <summary>Gets or sets the type of service.</summary>
    public string ServiceType { get; set; } = string.Empty;

    /// <summary>Gets or sets "import", "export" or "transit".</summary>
    public string Direction { get; set; } = CustomsDeclarationTypes.Import;

    /// <summary>Gets or sets the country of origin.</summary>
    public string? OriginCountry { get; set; }

    /// <summary>Gets or sets the country of destination.</summary>
    public string? DestinationCountry { get; set; }

    /// <summary>Gets or sets the Incoterms code.</summary>
    public string? Incoterms { get; set; }

    /// <summary>Gets or sets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; set; }

    /// <summary>Gets or sets the volume in cubic metres.</summary>
    public decimal VolumeM3 { get; set; }

    /// <summary>Gets or sets the number of packages.</summary>
    public int Packages { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
