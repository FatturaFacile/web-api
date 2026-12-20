// <copyright file="ItalianPayrollPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>A month of Italian payroll: the attendance goes to the consultant, the payslips come back and the salaries are paid.</summary>
public sealed class ItalianPayrollPeriod : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the legal entity the month is about (null for the whole company).</summary>
    public Guid? LegalEntityId { get; set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1 to 12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets a value indicating whether the thirteenth month salary is paid in the month.</summary>
    public bool IncludeTredicesima { get; set; }

    /// <summary>Gets or sets a value indicating whether the fourteenth month salary is paid in the month.</summary>
    public bool IncludeQuattordicesima { get; set; }

    /// <summary>Gets or sets the state, one of <see cref="ItalianPayrollPeriodStatuses"/>.</summary>
    public string Status { get; set; } = ItalianPayrollPeriodStatuses.AttendanceOpen;

    /// <summary>Gets or sets the consultant format of the export.</summary>
    public string? ExportFormat { get; set; }

    /// <summary>Gets or sets the SHA-256 of the export.</summary>
    public string? ExportChecksum { get; set; }

    /// <summary>Gets or sets when the attendance was validated.</summary>
    public DateTime? ValidatedAt { get; set; }

    /// <summary>Gets or sets who validated the attendance.</summary>
    public Guid? ValidatedBy { get; set; }

    /// <summary>Gets or sets when the attendance was exported.</summary>
    public DateTime? ExportedAt { get; set; }

    /// <summary>Gets or sets who exported the attendance.</summary>
    public Guid? ExportedBy { get; set; }

    /// <summary>Gets or sets when the salaries were paid.</summary>
    public DateTime? PaidAt { get; set; }

    /// <summary>Gets or sets the JSON report of the validation of the attendance.</summary>
    public string? ValidationReportJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
