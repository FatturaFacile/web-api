// <copyright file="ChildcareMonthlyBill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>The fees of a child for a month and the invoice that bills them (table "cc_monthly_bills").</summary>
public sealed class ChildcareMonthlyBill : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the month, yyyy-MM.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>Gets or sets the days present.</summary>
    public int AttendedDays { get; set; }

    /// <summary>Gets or sets the meals billed.</summary>
    public int Meals { get; set; }

    /// <summary>Gets or sets the fees before the subsidy, without tax.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the subsidy.</summary>
    public decimal SubsidyAmount { get; set; }

    /// <summary>Gets or sets the fees after the subsidy, without tax.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the subsidy rule applied.</summary>
    public Guid? SubsidyRuleId { get; set; }

    /// <summary>Gets or sets the invoice; none when there is nothing to pay.</summary>
    public Guid? InvoiceId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
