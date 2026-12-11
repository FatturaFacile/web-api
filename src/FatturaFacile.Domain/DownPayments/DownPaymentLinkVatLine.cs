// <copyright file="DownPaymentLinkVatLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The per-VAT-rate analytical line of a link (table "down_payment_link_vat_lines", Laravel "DownPaymentLinkVatLine"): what the document
/// states, what credit notes took back, what the final invoice deducted and what is still open at that rate.
/// </summary>
public sealed class DownPaymentLinkVatLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DownPaymentLinkVatLine"/> class, with nothing credited or deducted.
    /// </summary>
    /// <param name="linkId">The link.</param>
    /// <param name="vatCode">The VAT code ("IVA 22%" or "MWST 8.1%").</param>
    /// <param name="vatPercentage">The VAT rate.</param>
    /// <param name="net">The net.</param>
    /// <param name="vat">The VAT.</param>
    /// <param name="gross">The gross.</param>
    public DownPaymentLinkVatLine(Guid linkId, string vatCode, decimal vatPercentage, decimal net, decimal vat, decimal gross)
    {
        ArgumentNullException.ThrowIfNull(vatCode);
        LinkId = linkId;
        VatCode = vatCode;
        VatPercentage = vatPercentage;
        NetAmount = net;
        VatAmount = vat;
        GrossAmount = gross;
        RefreshResidual();
    }

    /// <summary>Initializes a new instance of the <see cref="DownPaymentLinkVatLine"/> class for the persistence layer.</summary>
    private DownPaymentLinkVatLine()
    {
        VatCode = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the link.</summary>
    public Guid LinkId { get; }

    /// <summary>Gets the VAT rate of the catalog, when known.</summary>
    public Guid? VatRateId { get; }

    /// <summary>Gets the VAT code.</summary>
    public string VatCode { get; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatPercentage { get; }

    /// <summary>Gets the net the document states.</summary>
    public decimal NetAmount { get; }

    /// <summary>Gets the VAT the document states.</summary>
    public decimal VatAmount { get; }

    /// <summary>Gets the gross the document states.</summary>
    public decimal GrossAmount { get; }

    /// <summary>Gets the net credited.</summary>
    public decimal CreditedNetAmount { get; private set; }

    /// <summary>Gets the VAT credited.</summary>
    public decimal CreditedVatAmount { get; private set; }

    /// <summary>Gets the gross credited.</summary>
    public decimal CreditedGrossAmount { get; private set; }

    /// <summary>Gets the net deducted by the final invoice.</summary>
    public decimal SettledNetAmount { get; private set; }

    /// <summary>Gets the VAT deducted by the final invoice.</summary>
    public decimal SettledVatAmount { get; private set; }

    /// <summary>Gets the gross deducted by the final invoice.</summary>
    public decimal SettledGrossAmount { get; private set; }

    /// <summary>Gets the net still open.</summary>
    public decimal ResidualNetAmount { get; private set; }

    /// <summary>Gets the VAT still open.</summary>
    public decimal ResidualVatAmount { get; private set; }

    /// <summary>Gets the gross still open.</summary>
    public decimal ResidualGrossAmount { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Adds a credit note to what was credited at this rate.</summary>
    /// <param name="net">The net credited.</param>
    /// <param name="vat">The VAT credited.</param>
    /// <param name="gross">The gross credited.</param>
    public void AddCredited(decimal net, decimal vat, decimal gross)
    {
        CreditedNetAmount = Round(CreditedNetAmount + net);
        CreditedVatAmount = Round(CreditedVatAmount + vat);
        CreditedGrossAmount = Round(CreditedGrossAmount + gross);
        RefreshResidual();
    }

    /// <summary>Adds a deduction of the final invoice to what was settled at this rate.</summary>
    /// <param name="net">The net deducted.</param>
    /// <param name="vat">The VAT deducted.</param>
    /// <param name="gross">The gross deducted.</param>
    public void AddSettled(decimal net, decimal vat, decimal gross)
    {
        SettledNetAmount = Round(SettledNetAmount + net);
        SettledVatAmount = Round(SettledVatAmount + vat);
        SettledGrossAmount = Round(SettledGrossAmount + gross);
        RefreshResidual();
    }

    /// <summary>Recomputes the residual columns from the invoiced, credited and settled ones.</summary>
    public void RefreshResidual()
    {
        ResidualNetAmount = Math.Max(0m, Round(NetAmount - CreditedNetAmount - SettledNetAmount));
        ResidualVatAmount = Math.Max(0m, Round(VatAmount - CreditedVatAmount - SettledVatAmount));
        ResidualGrossAmount = Math.Max(0m, Round(GrossAmount - CreditedGrossAmount - SettledGrossAmount));
    }

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
