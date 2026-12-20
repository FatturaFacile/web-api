// <copyright file="PayrollWithholdingTaxTariffRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A row of a cantonal withholding tax tariff, imported from the tariff file of the federal tax administration.</summary>
public sealed class PayrollWithholdingTaxTariffRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the canton.</summary>
    public string Canton { get; set; } = string.Empty;

    /// <summary>Gets or sets the tariff code.</summary>
    public string TariffCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day the row is valid.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the income the row starts at.</summary>
    public decimal IncomeFrom { get; set; }

    /// <summary>Gets or sets the size of the income step of the row.</summary>
    public decimal IncomeStep { get; set; }

    /// <summary>Gets or sets the minimum tax of the row.</summary>
    public decimal MinimumTax { get; set; }

    /// <summary>Gets or sets the tax rate of the row, in percent.</summary>
    public decimal RatePercent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
