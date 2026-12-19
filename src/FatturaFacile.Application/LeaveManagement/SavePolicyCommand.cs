// <copyright file="SavePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Creates a leave entitlement policy, or replaces the one with the given identifier: on a replacement the optional limits
/// (the entitlements by age, the carry-over, expiration months, comporto ceiling and so on) are set to what is sent, while a flag or
/// number that is not sent keeps its value.
/// </summary>
public sealed record SavePolicyCommand : ICommand<LmPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the policy to replace, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the leave type code.</summary>
    public string? LeaveType { get; init; }

    /// <summary>Gets the collective agreement or contract.</summary>
    public string? CcnlOrContractRef { get; init; }

    /// <summary>Gets the unit of the balances.</summary>
    public string? UnitMode { get; init; }

    /// <summary>Gets the entitlement of a year.</summary>
    public decimal? AnnualEntitlement { get; init; }

    /// <summary>Gets the entitlement up to the age of twenty.</summary>
    public decimal? AnnualEntitlementUnder20 { get; init; }

    /// <summary>Gets the entitlement from the age of fifty.</summary>
    public decimal? AnnualEntitlementOver50 { get; init; }

    /// <summary>Gets the hours of a working day.</summary>
    public decimal? HoursPerWorkday { get; init; }

    /// <summary>Gets how often the entitlement accrues.</summary>
    public string? AccrualFrequency { get; init; }

    /// <summary>Gets a value indicating whether the accrual follows the full-time equivalent.</summary>
    public bool? ProrateByFte { get; init; }

    /// <summary>Gets a value indicating whether the months of hiring and termination accrue in part.</summary>
    public bool? ProrateHireTermination { get; init; }

    /// <summary>Gets the days to work in a month for it to accrue in full.</summary>
    public int? MinDaysWorkedInMonthForAccrual { get; init; }

    /// <summary>Gets the most that is carried over.</summary>
    public decimal? MaxCarryOver { get; init; }

    /// <summary>Gets the months after which the carried over balance expires.</summary>
    public int? ExpirationMonths { get; init; }

    /// <summary>Gets a value indicating whether the Italian eighteen month alert applies.</summary>
    public bool? Inps18MonthAlertEnabled { get; init; }

    /// <summary>Gets a value indicating whether a request needs approval.</summary>
    public bool? RequiresApproval { get; init; }

    /// <summary>Gets a value indicating whether a request needs a medical certificate.</summary>
    public bool? RequiresMedicalCertificate { get; init; }

    /// <summary>Gets a value indicating whether a request needs the INPS protocol.</summary>
    public bool? RequiresInpsPuc { get; init; }

    /// <summary>Gets the days before the indemnity starts.</summary>
    public int? WaitingPeriodDays { get; init; }

    /// <summary>Gets the share of the pay the employer keeps paying.</summary>
    public decimal? EmployerIndemnityPercent { get; init; }

    /// <summary>Gets the share of the pay the insurer pays.</summary>
    public decimal? InsurerIndemnityPercent { get; init; }

    /// <summary>Gets the share the insurer pays in the second tier.</summary>
    public decimal? InsurerIndemnityPercentTier2 { get; init; }

    /// <summary>Gets the sick days of the comporto ceiling.</summary>
    public int? ComportoMaxDays { get; init; }

    /// <summary>Gets the months of the comporto window.</summary>
    public int? ComportoWindowMonths { get; init; }

    /// <summary>Gets the months of absence that do not reduce the Swiss vacation.</summary>
    public int? ChCurtailmentGraceMonths { get; init; }

    /// <summary>Gets a value indicating whether the Swiss vacation curtailment applies.</summary>
    public bool? ChCurtailmentEnabled { get; init; }

    /// <summary>Gets the days a month of law 104 permits.</summary>
    public decimal? Legge104MonthlyDaysLimit { get; init; }

    /// <summary>Gets a value indicating whether the leave is paid.</summary>
    public bool? IsPaid { get; init; }

    /// <summary>Gets a value indicating whether the policy is used.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the free metadata as a JSON object.</summary>
    public string? MetadataJson { get; init; }
}
