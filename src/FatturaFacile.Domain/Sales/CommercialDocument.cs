// <copyright file="CommercialDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A fiscal retail commercial document ("documento commerciale", table "commercial_documents": a receipt issued by the
/// point of sale). It is written by the fiscal retail module; this API only counts the sales of the year for the
/// document quota of the tenant.
/// </summary>
/// <param name="documentType">The kind of document ("sale" or a refund).</param>
/// <param name="fiscalYear">The fiscal year of the series.</param>
/// <param name="sequentialNumber">The sequential number inside the series.</param>
/// <param name="documentNumber">The number as printed.</param>
/// <param name="issueDate">The issue date.</param>
public sealed class CommercialDocument(string documentType, int fiscalYear, int sequentialNumber, string documentNumber, DateOnly issueDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The document type of a sale, the only type the document quota counts.
    /// </summary>
    public const string SaleType = "sale";

    /// <summary>
    /// The gateway status of a document not transmitted yet.
    /// </summary>
    public const string PendingGatewayStatus = "pending";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the kind of document.
    /// </summary>
    public string DocumentType { get; } = CatalogText.Required(documentType, 50, nameof(documentType));

    /// <summary>
    /// Gets the fiscal year of the series.
    /// </summary>
    public int FiscalYear { get; } = fiscalYear;

    /// <summary>
    /// Gets the sequential number inside the series.
    /// </summary>
    public int SequentialNumber { get; } = sequentialNumber;

    /// <summary>
    /// Gets the number as printed.
    /// </summary>
    public string DocumentNumber { get; } = CatalogText.Required(documentNumber, 255, nameof(documentNumber));

    /// <summary>
    /// Gets the issue date.
    /// </summary>
    public DateOnly IssueDate { get; } = issueDate;

    /// <summary>
    /// Gets the net total.
    /// </summary>
    public decimal TotalNet { get; private set; }

    /// <summary>
    /// Gets the total VAT.
    /// </summary>
    public decimal TotalTax { get; private set; }

    /// <summary>
    /// Gets the grand total.
    /// </summary>
    public decimal TotalGross { get; private set; }

    /// <summary>
    /// Gets the transmission status of the document.
    /// </summary>
    public string GatewayStatus { get; } = PendingGatewayStatus;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the totals of the document.
    /// </summary>
    /// <param name="totalNet">The net total.</param>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="totalGross">The grand total.</param>
    public void SetTotals(decimal totalNet, decimal totalTax, decimal totalGross)
    {
        TotalNet = totalNet;
        TotalTax = totalTax;
        TotalGross = totalGross;
    }
}
