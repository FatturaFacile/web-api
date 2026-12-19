// <copyright file="PayrollItalianSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The Italian payroll settings of a company: the INPS and INAIL codes and the INPS rates.</summary>
public sealed class PayrollItalianSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default INPS rate paid by the employee, in percent.</summary>
    public const decimal DefaultEmployeeInpsRatePercent = 9.19m;

    /// <summary>The default INPS rate paid by the employer, in percent.</summary>
    public const decimal DefaultEmployerInpsRatePercent = 29m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the INPS company number.</summary>
    public string? InpsCompanyNumber { get; set; }

    /// <summary>Gets or sets the INPS office code.</summary>
    public string? InpsOfficeCode { get; set; }

    /// <summary>Gets or sets the INAIL code.</summary>
    public string? InailCode { get; set; }

    /// <summary>Gets or sets the INPS rate paid by the employee, in percent.</summary>
    public decimal EmployeeInpsRatePercent { get; set; } = DefaultEmployeeInpsRatePercent;

    /// <summary>Gets or sets the INPS rate paid by the employer, in percent.</summary>
    public decimal EmployerInpsRatePercent { get; set; } = DefaultEmployerInpsRatePercent;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
