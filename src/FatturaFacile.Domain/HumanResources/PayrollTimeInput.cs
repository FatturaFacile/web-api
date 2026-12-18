// <copyright file="PayrollTimeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A variable payroll input worked out from the working time of an employee in a month: one per employee, month and wage type.
/// Running the transfer again overwrites it.
/// </summary>
public sealed class PayrollTimeInput : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1 to 12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the wage type.</summary>
    public string WageTypeCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the hours.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the rate of an hour.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
