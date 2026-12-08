// <copyright file="BezugsteuerDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.SwissVat;

/// <summary>
/// Detects cross-border foreign supplier acquisitions subject to Swiss Bezugsteuer (Art. 45 LIVA -> Box 382/383).
/// </summary>
public static class BezugsteuerDetector
{
    /// <summary>
    /// The words of each category; the first category with a matching word wins, in this order.
    /// </summary>
    private static readonly (BezugsteuerCategory Category, string[] Keywords)[] CategoryKeywords =
    [
        (BezugsteuerCategory.SoftwareCloud, ["software", "saas", "cloud", "aws", "azure", "gcp", "google cloud", "microsoft", "github", "license", "licenza", "lizenz", "hosting", "subscription", "adobe", "slack", "atlassian"]),
        (BezugsteuerCategory.Consulting, ["consulting", "consulenza", "beratung", "conseil", "advisory", "legal", "audit", "strategy", "treuhand"]),
        (BezugsteuerCategory.ItServices, ["it service", "development", "sviluppo", "programmierung", "maintenance", "support", "api"]),
        (BezugsteuerCategory.Marketing, ["marketing", "ads", "advertising", "google ads", "meta", "linkedin", "seo", "pubblicit\u00e0", "werbung"]),
        (BezugsteuerCategory.Telecom, ["telecom", "telephony", "voip", "sms", "bandwidth", "internet"]),
        (BezugsteuerCategory.Royalties, ["royalty", "royalties", "trademark", "patent", "copyright", "brevetto"]),
    ];

    /// <summary>
    /// Determines whether a supplier invoice originates outside the CH/LI domestic VAT territory without Swiss MWST charged.
    /// </summary>
    /// <param name="supplierCountry">ISO 3166-1 alpha-2 country code.</param>
    /// <param name="chargedSwissVatAmount">Domestic Swiss VAT already charged on the invoice.</param>
    /// <returns>True when Bezugsteuer applies.</returns>
    public static bool IsSubjectToBezugsteuer(string? supplierCountry, decimal chargedSwissVatAmount)
    {
        if (string.IsNullOrWhiteSpace(supplierCountry) || chargedSwissVatAmount > 0m)
        {
            return false;
        }

        var normalized = supplierCountry.Trim().ToUpperInvariant();
        return !string.Equals(normalized, "CH", StringComparison.Ordinal)
            && !string.Equals(normalized, "LI", StringComparison.Ordinal);
    }

    /// <summary>
    /// Infers the Bezugsteuer service category from supplier/description keywords.
    /// </summary>
    /// <param name="description">Invoice or service description.</param>
    /// <returns>The inferred <see cref="BezugsteuerCategory"/>.</returns>
    public static BezugsteuerCategory InferCategory(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return BezugsteuerCategory.OtherCrossBorderService;
        }

        var lower = description.ToLowerInvariant();
        foreach (var (category, keywords) in CategoryKeywords)
        {
            if (keywords.Any(keyword => lower.Contains(keyword, StringComparison.Ordinal)))
            {
                return category;
            }
        }

        return BezugsteuerCategory.OtherCrossBorderService;
    }

    /// <summary>
    /// Evaluates a cross-border supplier invoice and builds a detected <see cref="BezugsteuerEntryDto"/> when applicable.
    /// </summary>
    /// <param name="supplierName">Supplier name.</param>
    /// <param name="supplierCountry">Supplier ISO country code.</param>
    /// <param name="invoiceNumber">Invoice number.</param>
    /// <param name="invoiceDate">Invoice date.</param>
    /// <param name="description">Service description.</param>
    /// <param name="netAmountChf">Net amount in CHF.</param>
    /// <param name="chargedSwissVatAmount">Domestic Swiss VAT charged (0 for cross-border reverse charge).</param>
    /// <param name="method">Company accounting method.</param>
    /// <returns>A detected entry DTO, or null when not subject to Bezugsteuer.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Public detection contract mirrors the supplier-invoice fields one to one; changing it would break existing callers.")]
    public static BezugsteuerEntryDto? Evaluate(
        string supplierName,
        string supplierCountry,
        string invoiceNumber,
        DateOnly invoiceDate,
        string description,
        decimal netAmountChf,
        decimal chargedSwissVatAmount,
        SwissVatMethod method)
    {
        if (!IsSubjectToBezugsteuer(supplierCountry, chargedSwissVatAmount) || netAmountChf <= 0m)
        {
            return null;
        }

        var epoch = SwissVatRateSchedule.ForDate(invoiceDate);
        var rate = epoch.StandardRate;
        var tax = SwissVatRateSchedule.RoundSwiss(netAmountChf * rate / 100m);
        var deductible = method == SwissVatMethod.Effective ? tax : 0m;

        return new BezugsteuerEntryDto(
            Id: Guid.NewGuid(),
            SupplierName: supplierName,
            SupplierCountry: supplierCountry.Trim().ToUpperInvariant(),
            InvoiceNumber: invoiceNumber,
            InvoiceDate: invoiceDate,
            ServiceCategory: InferCategory(description),
            Description: description,
            NetAmountChf: Math.Round(netAmountChf, 2, MidpointRounding.AwayFromZero),
            VatRatePercent: rate,
            TaxAmountChf: tax,
            DeductibleInputTaxChf: deductible,
            AfcBox: epoch.BezugsteuerBox,
            Status: BezugsteuerStatus.Detected);
    }
}
