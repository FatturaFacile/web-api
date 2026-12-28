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
public sealed class CommercialDocument(string documentType, int fiscalYear, int sequentialNumber, string documentNumber, DateOnly issueDate) : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>
    /// The document type of a sale, the only type the document quota counts.
    /// </summary>
    public const string SaleType = "sale";

    /// <summary>
    /// The document type that cancels a whole sale.
    /// </summary>
    public const string VoidType = "void";

    /// <summary>
    /// The document type of goods given back.
    /// </summary>
    public const string ReturnType = "return";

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
    /// Gets or sets the transmission status of the document.
    /// </summary>
    public string GatewayStatus { get; set; } = PendingGatewayStatus;

    /// <summary>Gets or sets the transmission channel.</summary>
    public string Gateway { get; set; } = "none";

    /// <summary>Gets or sets the reference given by the channel.</summary>
    public string? GatewayReference { get; set; }

    /// <summary>Gets or sets the error of the last transmission.</summary>
    public string? GatewayError { get; set; }

    /// <summary>Gets or sets the idempotency key of the transmission, the same on every attempt.</summary>
    public Guid? TransmissionKey { get; set; }

    /// <summary>Gets or sets the till sale the document was issued for.</summary>
    public Guid? PosSaleId { get; set; }

    /// <summary>Gets or sets the sale document a void or return corrects.</summary>
    public Guid? RelatedDocumentId { get; set; }

    /// <summary>Gets or sets the payment method as printed.</summary>
    public string? PaymentMethod { get; set; }

    /// <summary>Gets or sets the buyer, when one was named.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the tax code of the buyer.</summary>
    public string? CustomerFiscalCode { get; set; }

    /// <summary>Gets or sets the VAT number of the buyer.</summary>
    public string? CustomerVatNumber { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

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
