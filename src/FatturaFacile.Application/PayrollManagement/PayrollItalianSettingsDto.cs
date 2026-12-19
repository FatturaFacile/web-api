// <copyright file="PayrollItalianSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The Italian payroll settings of the company, as returned to clients.</summary>
public sealed record PayrollItalianSettingsDto
{
    /// <summary>Gets the identifier, none while the company has not stored settings yet.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company, none for the default settings.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the INPS company number.</summary>
    public string? InpsCompanyNumber { get; init; }

    /// <summary>Gets the INPS office code.</summary>
    public string? InpsOfficeCode { get; init; }

    /// <summary>Gets the INAIL code.</summary>
    public string? InailCode { get; init; }

    /// <summary>Gets the INPS rate of the employee, in percent.</summary>
    public string EmployeeInpsRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the INPS rate of the employer, in percent.</summary>
    public string EmployerInpsRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the settings are the defaults that no company has stored.</summary>
    public bool IsGeneric { get; init; }
}
