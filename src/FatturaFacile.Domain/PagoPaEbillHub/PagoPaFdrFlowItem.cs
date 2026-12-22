// <copyright file="PagoPaFdrFlowItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>One payment line of a flow of the settlement ("pagopa_fdr_flow_items").</summary>
public sealed class PagoPaFdrFlowItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the flow.</summary>
    public Guid FdrFlowId { get; set; }

    /// <summary>Gets or sets the debt position the line pays.</summary>
    public Guid? DebtPositionId { get; set; }

    /// <summary>Gets or sets the installment the line pays.</summary>
    public Guid? InstallmentId { get; set; }

    /// <summary>Gets or sets the unique payment identifier (IUV).</summary>
    public string Iuv { get; set; } = string.Empty;

    /// <summary>Gets or sets the unique collection identifier (IUR).</summary>
    public string Iur { get; set; } = string.Empty;

    /// <summary>Gets or sets what was paid, in cents.</summary>
    public long PaidAmountCents { get; set; }

    /// <summary>Gets or sets the outcome code of the payment; "0" is paid.</summary>
    public string OutcomeCode { get; set; } = "0";

    /// <summary>Gets or sets the date of the outcome.</summary>
    public DateOnly? SettlementDate { get; set; }

    /// <summary>Gets or sets how the line relates to the debt positions, see <see cref="FdrItemMatchStatuses"/>.</summary>
    public string MatchStatus { get; set; } = FdrItemMatchStatuses.Unmatched;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
