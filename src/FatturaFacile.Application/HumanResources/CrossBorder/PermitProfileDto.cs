// <copyright file="PermitProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>A work permit profile.</summary>
public sealed record PermitProfileDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the type.</summary>
    public string PermitType { get; init; } = string.Empty;

    /// <summary>Gets the number or the mask.</summary>
    public string? PermitNumber { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? IssuingCanton { get; init; }

    /// <summary>Gets the issue date.</summary>
    public DateOnly? IssueDate { get; init; }

    /// <summary>Gets the expiry date.</summary>
    public DateOnly? PermitExpiryDate { get; init; }

    /// <summary>Gets when the renewal was filed.</summary>
    public DateOnly? RenewalSubmittedAt { get; init; }

    /// <summary>Gets the regime.</summary>
    public string CrossBorderRegime { get; init; } = string.Empty;

    /// <summary>Gets the first cross-border day.</summary>
    public DateOnly? FirstCrossBorderEmploymentDate { get; init; }

    /// <summary>Gets a value indicating whether the weekly return is confirmed.</summary>
    public bool WeeklyReturnConfirmed { get; init; }

    /// <summary>Gets when the weekly return was checked.</summary>
    public DateOnly? WeeklyReturnLastVerifiedAt { get; init; }

    /// <summary>Gets the cap.</summary>
    public decimal RemoteWorkDaysCapPercent { get; init; }

    /// <summary>Gets the yearly working days.</summary>
    public int AnnualWorkingDaysBaseline { get; init; }

    /// <summary>Gets the days used.</summary>
    public decimal RemoteWorkDaysUsedYtd { get; init; }

    /// <summary>Gets the share used.</summary>
    public decimal TeleworkPercentageYtd { get; init; }

    /// <summary>Gets the alert level.</summary>
    public string TeleworkAlertLevel { get; init; } = string.Empty;
}
