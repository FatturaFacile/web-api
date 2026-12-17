// <copyright file="ContractSalaryComponent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A recurring pay item of an employment contract.</summary>
public sealed class ContractSalaryComponent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contract.</summary>
    public Guid ContractId { get; set; }

    /// <summary>Gets or sets the payroll wage type code.</summary>
    public string WageTypeCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount per frequency.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the frequency, "monthly" or "annual".</summary>
    public string Frequency { get; set; } = "monthly";

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
