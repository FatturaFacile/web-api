// <copyright file="DeliveryNoteAdrSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>The ADR snapshot and transport assignment of a delivery note.</summary>
public sealed class DeliveryNoteAdrSummary : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the delivery note.</summary>
    public Guid DeliveryNoteId { get; set; }

    /// <summary>Gets or sets the total ADR points.</summary>
    public decimal TotalAdrPoints { get; set; }

    /// <summary>Gets or sets a value indicating whether the 1,000 point exemption applies.</summary>
    public bool Is1000PointsExempt { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a prohibited mixed loading was found.</summary>
    public bool HasMixedLoadingViolation { get; set; }

    /// <summary>Gets or sets the most restrictive tunnel code.</summary>
    public string? RestrictiveTunnelCode { get; set; }

    /// <summary>Gets or sets the category breakdown as JSON.</summary>
    public string? CategoryBreakdownJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the driver certificate is valid, when checked.</summary>
    public bool? DriverAdrValid { get; set; }

    /// <summary>Gets or sets the warnings as JSON.</summary>
    public string? AdrValidationWarningsJson { get; set; }

    /// <summary>Gets or sets the assigned driver certificate.</summary>
    public Guid? DriverCertificateId { get; set; }

    /// <summary>Gets or sets the assigned vehicle profile.</summary>
    public Guid? VehicleProfileId { get; set; }

    /// <summary>Gets or sets the instant of the calculation.</summary>
    public DateTime CalculatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
