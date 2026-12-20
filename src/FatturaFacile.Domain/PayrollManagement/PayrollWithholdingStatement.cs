// <copyright file="PayrollWithholdingStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The withholding tax statement of a canton for a period, once it was closed.</summary>
public sealed class PayrollWithholdingStatement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a closed statement.</summary>
    public const string Closed = "closed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the type of the period (monthly, quarterly or annual).</summary>
    public string PeriodType { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the period inside the year.</summary>
    public int Period { get; set; }

    /// <summary>Gets or sets the canton.</summary>
    public string Canton { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Closed;

    /// <summary>Gets or sets when the statement was closed.</summary>
    public DateTime ClosedAt { get; set; }

    /// <summary>Gets or sets the number of employees of the statement.</summary>
    public int EmployeeCount { get; set; }

    /// <summary>Gets or sets the total gross salary.</summary>
    public decimal TotalGrossSalary { get; set; }

    /// <summary>Gets or sets the total basis of the withholding tax.</summary>
    public decimal TotalWithholdingTaxBasis { get; set; }

    /// <summary>Gets or sets the total withholding tax.</summary>
    public decimal TotalWithholdingTax { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
