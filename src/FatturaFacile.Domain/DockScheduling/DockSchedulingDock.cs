// <copyright file="DockSchedulingDock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The scheduling attributes of a WMS dock door (a "loading dock" of the dock scheduling module).</summary>
public sealed class DockSchedulingDock : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>Gets or sets the version that serialises the slot bookings of the dock.</summary>
    public int LockVersion { get; set; }

    /// <summary>Gets or sets the tenant id.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the company id.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the dock door id.</summary>
    public Guid DockDoorId { get; set; }

    /// <summary>Gets or sets the dock type.</summary>
    public string DockType { get; set; } = DockStatuses.HydraulicRamp;

    /// <summary>Gets or sets the hourly capacity pallets.</summary>
    public int? HourlyCapacityPallets { get; set; }

    /// <summary>Gets or sets the max vehicle length m.</summary>
    public decimal? MaxVehicleLengthM { get; set; }

    /// <summary>Gets or sets the required equipment.</summary>
    public string? RequiredEquipment { get; set; }

    /// <summary>Gets or sets the operating hours.</summary>
    public string? OperatingHours { get; set; }

    /// <summary>Gets or sets the slot rules.</summary>
    public string? SlotRules { get; set; }

    /// <summary>Assign tenant.</summary>
    /// <param name="tenantId">The tenant id.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assign company.</summary>
    /// <param name="companyId">The company id.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
