// <copyright file="PayrollAbsence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A period an employee was absent, with the part of the pay it reduces (Laravel "payroll_absences").</summary>
public sealed class PayrollAbsence : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the kind of absence (see <see cref="PayrollAbsenceTypes"/>).</summary>
    public string AbsenceType { get; set; } = PayrollAbsenceTypes.Sickness;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the part of the working time missed, in percent.</summary>
    public decimal Percent { get; set; } = 100m;

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
