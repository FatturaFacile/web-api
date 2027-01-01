// <copyright file="ConsignmentAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// A consignment, approval or loan agreement with a customer or a supplier.
/// </summary>
public sealed class ConsignmentAgreement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string AgreementNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the partner contact.</summary>
    public Guid PartnerId { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = ConsignmentVocabulary.Outbound;

    /// <summary>Gets or sets the type.</summary>
    public string AgreementType { get; set; } = ConsignmentVocabulary.CallOffStock;

    /// <summary>Gets or sets the fiscal jurisdiction.</summary>
    public string FiscalJurisdiction { get; set; } = ConsignmentVocabulary.ItalyEu;

    /// <summary>Gets or sets the virtual warehouse of the partner.</summary>
    public Guid? VirtualWarehouseId { get; set; }

    /// <summary>Gets or sets the days by which the goods must be invoiced or returned.</summary>
    public int StatutoryMaxDaysLimit { get; set; } = ConsignmentRules.StatutoryMaxDays;

    /// <summary>Gets or sets a value indicating whether the deadline invoices automatically where the law does not force it.</summary>
    public bool AutoInvoiceOnExpiry { get; set; } = true;

    /// <summary>Gets or sets the quantity below which a restock is suggested.</summary>
    public decimal? MinStockThreshold { get; set; }

    /// <summary>Gets or sets the quantity a restock targets.</summary>
    public decimal? MaxStockThreshold { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ConsignmentVocabulary.Active;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
