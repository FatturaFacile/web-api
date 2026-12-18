// <copyright file="TimeProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How the working time of a user is recorded and what the law allows.</summary>
public sealed class TimeProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the recording mode.</summary>
    public string Mode { get; set; } = "Detailed";

    /// <summary>Gets or sets the jurisdiction (IT or CH).</summary>
    public string? Jurisdiction { get; set; }

    /// <summary>Gets or sets the canton that decides the public holidays.</summary>
    public string? Canton { get; set; }

    /// <summary>Gets or sets the legal weekly maximum, in hours.</summary>
    public int LegalMaxWeeklyHours { get; set; } = 45;

    /// <summary>Gets or sets the contractual weekly hours.</summary>
    public decimal WeeklyHours { get; set; } = 42m;

    /// <summary>Gets or sets the working days a week.</summary>
    public int WorkDaysPerWeek { get; set; } = 5;

    /// <summary>Gets or sets the date the agreement on the recording was signed.</summary>
    public DateOnly? AgreementDate { get; set; }

    /// <summary>Gets or sets the first day the agreement on the recording is in force.</summary>
    public DateOnly? AgreementValidFrom { get; set; }

    /// <summary>Gets or sets the last day the agreement on the recording is in force.</summary>
    public DateOnly? AgreementValidTo { get; set; }

    /// <summary>Gets or sets who agreed to the simplified recording: "collective" or "individual".</summary>
    public string? AgreementBasis { get; set; }

    /// <summary>Gets or sets the share of the working time the employee organizes freely, in percent.</summary>
    public int? AutonomyPercent { get; set; }

    /// <summary>Gets or sets the reference of the collective agreement that allows the waiver.</summary>
    public string? CollectiveAgreementReference { get; set; }

    /// <summary>Gets or sets the annual gross salary of the waiver, protected: it is never returned.</summary>
    public string? AnnualGrossSalaryProtected { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee regularly works at night.</summary>
    public bool IsRegularNightWorker { get; set; }

    /// <summary>Gets or sets the most minutes the time bank of the user can hold; none means no cap.</summary>
    public int? TimeBankCapMinutes { get; set; }

    /// <summary>Gets or sets the months a time bank credit stays usable; none means it never expires.</summary>
    public int? TimeBankExpiryMonths { get; set; }

    /// <summary>Gets or sets the hire date, when it differs from the employee record.</summary>
    public DateOnly? HireDate { get; set; }

    /// <summary>Gets or sets the termination date, when it differs from the employee record.</summary>
    public DateOnly? TerminationDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the geolocation of the clock events is allowed.</summary>
    public bool GeolocationEnabled { get; set; }

    /// <summary>Gets or sets the instant the employee acknowledged the privacy notice.</summary>
    public DateTime? PrivacyNoticeAcknowledgedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
