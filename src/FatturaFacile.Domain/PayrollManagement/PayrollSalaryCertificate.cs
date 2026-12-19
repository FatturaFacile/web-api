// <copyright file="PayrollSalaryCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The Swiss salary certificate of an employee for a year, with the boxes of the official form.</summary>
public sealed class PayrollSalaryCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the first day of the employment in the year.</summary>
    public DateOnly PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the employment in the year.</summary>
    public DateOnly PeriodTo { get; set; }

    /// <summary>Gets or sets box 1, the salary.</summary>
    public decimal Box1Salary { get; set; }

    /// <summary>Gets or sets box 2, the fringe benefits.</summary>
    public decimal Box2Benefits { get; set; }

    /// <summary>Gets or sets box 3, the irregular payments.</summary>
    public decimal Box3Irregular { get; set; }

    /// <summary>Gets or sets box 4, the capital payments.</summary>
    public decimal Box4Capital { get; set; }

    /// <summary>Gets or sets box 7, the other payments.</summary>
    public decimal Box7Other { get; set; }

    /// <summary>Gets or sets box 8, the gross total.</summary>
    public decimal Box8Gross { get; set; }

    /// <summary>Gets or sets box 9, the AHV, IV, EO, ALV and NBU contributions.</summary>
    public decimal Box9SocialContributions { get; set; }

    /// <summary>Gets or sets box 10, the contributions to the pension fund.</summary>
    public decimal Box10Pension { get; set; }

    /// <summary>Gets or sets box 11, the net total.</summary>
    public decimal Box11Net { get; set; }

    /// <summary>Gets or sets box 12, the withholding tax.</summary>
    public decimal Box12WithholdingTax { get; set; }

    /// <summary>Gets or sets box 13, the expense reimbursements.</summary>
    public decimal Box13Expenses { get; set; }

    /// <summary>Gets or sets the remarks.</summary>
    public string? Remarks { get; set; }

    /// <summary>Gets or sets when the certificate was generated.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
