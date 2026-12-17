// <copyright file="Department.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A node of the organisation structure.</summary>
public sealed class Department : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the parent department.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the business unit.</summary>
    public Guid? BusinessUnitId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the employee who manages the department.</summary>
    public Guid? ManagerEmployeeId { get; set; }

    /// <summary>Gets or sets a value indicating whether the department is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
