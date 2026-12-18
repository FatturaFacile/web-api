// <copyright file="AttEmployeeProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// The attendance rules of an employee that the working time profile of human resources does not carry: the cross-border commuter
/// flag and the telework quota, the meal voucher, the geofence and remote work permissions, the mandatory break and the badge.
/// </summary>
public sealed class AttEmployeeProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the person, the user of the employee.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee lives in Italy and works in Switzerland.</summary>
    public bool IsCrossBorderCommuter { get; set; }

    /// <summary>Gets or sets the telework quota in percent of the working days.</summary>
    public decimal TeleworkMaxPercentage { get; set; } = 25m;

    /// <summary>Gets or sets a value indicating whether the employee earns meal vouchers.</summary>
    public bool MealVoucherEligible { get; set; }

    /// <summary>Gets or sets the minutes a day must last to earn a meal voucher.</summary>
    public int MealVoucherMinWorkedMinutes { get; set; } = 360;

    /// <summary>Gets or sets a value indicating whether an on-site punch must be inside a geofence.</summary>
    public bool GeofencingRequiredOnsite { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee may work remotely.</summary>
    public bool AllowRemoteSmartWorking { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a missing mandatory break is deducted from the worked time.</summary>
    public bool AutoDeductMandatoryBreak { get; set; }

    /// <summary>Gets or sets the badge of the employee.</summary>
    public string? BadgeIdentifier { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
