// <copyright file="WorkPermitProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Swiss work permit and Italy-Switzerland cross-border profile of an employee.</summary>
public sealed class WorkPermitProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the permit type.</summary>
    public string PermitType { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected permit number.</summary>
    public string? PermitNumber { get; set; }

    /// <summary>Gets or sets the issuing canton.</summary>
    public string? IssuingCanton { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>Gets or sets the expiry date.</summary>
    public DateOnly? PermitExpiryDate { get; set; }

    /// <summary>Gets or sets when the renewal was filed.</summary>
    public DateOnly? RenewalSubmittedAt { get; set; }

    /// <summary>Gets or sets the cross-border tax regime.</summary>
    public string CrossBorderRegime { get; set; } = CrossBorderRegimes.NotApplicable;

    /// <summary>Gets or sets the first day of cross-border employment.</summary>
    public DateOnly? FirstCrossBorderEmploymentDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the weekly return is confirmed.</summary>
    public bool WeeklyReturnConfirmed { get; set; }

    /// <summary>Gets or sets when the weekly return was last checked.</summary>
    public DateOnly? WeeklyReturnLastVerifiedAt { get; set; }

    /// <summary>Gets or sets the cap of remote work, in percent of the yearly working days.</summary>
    public decimal RemoteWorkDaysCapPercent { get; set; } = 25m;

    /// <summary>Gets or sets the yearly working days.</summary>
    public int AnnualWorkingDaysBaseline { get; set; } = 220;

    /// <summary>Gets or sets the remote work days used in the current year.</summary>
    public decimal RemoteWorkDaysUsedYtd { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
