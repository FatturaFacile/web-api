// <copyright file="ItalianPayrollDistribution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The payslip (and the annual certification) of an employee for a month, handed to the employee.</summary>
public sealed class ItalianPayrollDistribution : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the period.</summary>
    public Guid PayrollPeriodId { get; set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the document of the payslip.</summary>
    public Guid? CedolinoPdfDocumentId { get; set; }

    /// <summary>Gets or sets the document of the annual certification.</summary>
    public Guid? CuPdfDocumentId { get; set; }

    /// <summary>Gets or sets the net salary of the employee.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets when the employee first opened a document.</summary>
    public DateTime? ViewedByEmployeeAt { get; set; }

    /// <summary>Gets or sets the address the employee first opened a document from.</summary>
    public string? ViewedFromIp { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
