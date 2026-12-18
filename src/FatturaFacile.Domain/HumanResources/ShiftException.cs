// <copyright file="ShiftException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A day that departs from the sequences: for one employee, a department or the whole company. Without a shift type the day
/// stays free.
/// </summary>
[SuppressMessage("Major Code Smell", "S2166:Classes named like \"Exception\" should extend \"Exception\" or a subclass", Justification = "A shift exception is a day that departs from the plan (an entity), not a .NET exception.")]
public sealed class ShiftException : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly ExceptionDate { get; set; }

    /// <summary>Gets or sets the employee; null when the exception is not for one employee.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the department; null when the exception is for an employee or the whole company.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the shift type of the day; null leaves the day free.</summary>
    public Guid? ShiftTypeId { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
