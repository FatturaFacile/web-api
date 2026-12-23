// <copyright file="PagoPaFdrFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>A flow of the settlement (FdR): what a payment service provider sent to the creditor in one transfer ("pagopa_fdr_flows").</summary>
public sealed class PagoPaFdrFlow : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the configuration of the creditor.</summary>
    public Guid ConfigId { get; set; }

    /// <summary>Gets or sets the identifier of the flow.</summary>
    public string FlowId { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the flow.</summary>
    public DateOnly FlowDate { get; set; }

    /// <summary>Gets or sets the payment service provider.</summary>
    public string? PspId { get; set; }

    /// <summary>Gets or sets the name of the payment service provider.</summary>
    public string? PspName { get; set; }

    /// <summary>Gets or sets the unique regulation identifier (IUR) of the transfer.</summary>
    public string Iur { get; set; } = string.Empty;

    /// <summary>Gets or sets the date the money moved.</summary>
    public DateOnly? RegulationDate { get; set; }

    /// <summary>Gets or sets the number of payments the flow states.</summary>
    public int TotalPaymentsCount { get; set; }

    /// <summary>Gets or sets the total the flow states, in cents.</summary>
    public long TotalAmountCents { get; set; }

    /// <summary>Gets or sets the payload as it was received.</summary>
    public string? RawPayload { get; set; }

    /// <summary>Gets or sets the bank credit the flow was matched with.</summary>
    public Guid? MatchedBankTransactionId { get; set; }

    /// <summary>Gets or sets where the flow stands, see <see cref="FdrStatuses"/>.</summary>
    public string ReconciliationStatus { get; set; } = FdrStatuses.Imported;

    /// <summary>Gets or sets the difference between the bank credit and the flow, in cents.</summary>
    public long DiscrepancyCents { get; set; }

    /// <summary>Gets or sets what was found wrong, as a JSON array of texts.</summary>
    public string? DiscrepancyNotes { get; set; }

    /// <summary>Gets or sets when the flow was reconciled.</summary>
    public DateTime? ReconciledAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
