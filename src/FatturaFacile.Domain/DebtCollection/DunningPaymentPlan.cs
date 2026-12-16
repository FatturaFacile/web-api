// <copyright file="DunningPaymentPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>A payment plan (piano di rientro) agreed with a customer; while it is active it suspends dunning. The Laravel table "dc_payment_plans".</summary>
public sealed class DunningPaymentPlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the total the plan repays.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the first day of the plan.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day of the plan.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="DunningPlanStatuses"/>.</summary>
    public string Status { get; set; } = DunningPlanStatuses.Active;

    /// <summary>Gets or sets the JSON list of the open items the plan covers; empty covers every item of the customer.</summary>
    public string ReceivableItemIds { get; set; } = "[]";

    /// <summary>Gets or sets the JSON list of the installments, each with a due date and an amount.</summary>
    public string Installments { get; set; } = "[]";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
