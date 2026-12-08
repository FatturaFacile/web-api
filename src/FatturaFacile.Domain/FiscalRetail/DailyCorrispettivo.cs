// <copyright file="DailyCorrispettivo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>
/// The corrispettivi of one closed business day, VAT rate and nature (Laravel module "26_FiscalRetail", table
/// "daily_corrispettivi"). The fiscal retail module that closes the days is not ported yet: this slice only reads the rows to
/// bring them to the receipts register.
/// </summary>
/// <param name="businessDate">The business day.</param>
/// <param name="taxRate">The VAT rate.</param>
/// <param name="vatNature">The nature, empty when VAT is charged.</param>
public sealed class DailyCorrispettivo(DateOnly businessDate, decimal taxRate, string vatNature) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the business day.</summary>
    public DateOnly BusinessDate { get; } = businessDate;

    /// <summary>Gets the VAT rate.</summary>
    public decimal TaxRate { get; } = taxRate;

    /// <summary>Gets the nature, empty when VAT is charged.</summary>
    public string VatNature { get; } = vatNature ?? throw new ArgumentNullException(nameof(vatNature));

    /// <summary>Gets the net sales.</summary>
    public decimal SalesNet { get; private set; }

    /// <summary>Gets the sales VAT.</summary>
    public decimal SalesTax { get; private set; }

    /// <summary>Gets the gross sales.</summary>
    public decimal SalesGross { get; private set; }

    /// <summary>Gets the voided gross amount.</summary>
    public decimal VoidedGross { get; }

    /// <summary>Gets the returned gross amount.</summary>
    public decimal ReturnedGross { get; }

    /// <summary>Gets the net total of the day.</summary>
    public decimal TotalNet { get; private set; }

    /// <summary>Gets the VAT total of the day.</summary>
    public decimal TotalTax { get; private set; }

    /// <summary>Gets the gross total of the day.</summary>
    public decimal TotalGross { get; private set; }

    /// <summary>Gets the number of documents.</summary>
    public int DocumentCount { get; private set; }

    /// <summary>Gets the transmission gateway.</summary>
    public string Gateway { get; } = "none";

    /// <summary>Gets the status of the transmission.</summary>
    public string GatewayStatus { get; } = "pending";

    /// <summary>Gets the reference of the transmission.</summary>
    public string? GatewayReference { get; }

    /// <summary>Gets the error of the transmission.</summary>
    public string? GatewayError { get; }

    /// <summary>Gets the idempotency key of the transmission.</summary>
    public Guid? TransmissionKey { get; }

    /// <summary>Gets the instant the day was closed (UTC).</summary>
    public DateTime ClosedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the totals of the closed day (sales equal to the totals; voids and returns zero).
    /// </summary>
    /// <param name="net">The net total.</param>
    /// <param name="tax">The VAT total.</param>
    /// <param name="documents">The number of documents.</param>
    /// <param name="closedAt">The instant the day was closed (UTC).</param>
    public void Close(decimal net, decimal tax, int documents, DateTime closedAt)
    {
        SalesNet = net;
        SalesTax = tax;
        SalesGross = net + tax;
        TotalNet = net;
        TotalTax = tax;
        TotalGross = net + tax;
        DocumentCount = documents;
        ClosedAt = closedAt;
    }
}
