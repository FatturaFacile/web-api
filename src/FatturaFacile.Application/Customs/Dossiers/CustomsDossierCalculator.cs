// <copyright file="CustomsDossierCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>The arithmetic of a dossier.</summary>
public static class CustomsDossierCalculator
{
    /// <summary>Computes revenue, costs and margin.</summary>
    /// <param name="currency">The currency of the dossier.</param>
    /// <param name="charges">Its charges.</param>
    /// <returns>The profitability.</returns>
    public static CustomsDossierProfitabilityDto Profitability(string currency, IReadOnlyList<CustomsDossierCharge> charges)
    {
        ArgumentNullException.ThrowIfNull(charges);
        var revenue = charges.Where(IsRevenue).Sum(c => c.Amount);
        var direct = charges.Where(c => IsCost(c) && c.IsDirect).Sum(c => c.Amount);
        var indirect = charges.Where(c => IsCost(c) && !c.IsDirect).Sum(c => c.Amount);
        var contribution = revenue - direct;
        var result = contribution - indirect;
        var percent = revenue == 0m ? 0m : result * 100m / revenue;
        return new CustomsDossierProfitabilityDto(currency, Round(revenue), Round(direct), Round(indirect), Round(contribution), Round(result), Round(percent));
    }

    /// <summary>Keeps the last version of each decision (movement reference number and document type).</summary>
    /// <param name="decisions">The decisions.</param>
    /// <returns>The latest versions.</returns>
    public static IReadOnlyList<CustomsAssessmentSummaryDto> Latest(IEnumerable<CustomsAssessmentSummaryDto> decisions)
    {
        ArgumentNullException.ThrowIfNull(decisions);
        return [.. decisions.GroupBy(d => (d.Mrn, d.DocumentType)).Select(g => g.OrderBy(d => d.Version).Last())];
    }

    /// <summary>Gets the charge category of a decision.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns>Import VAT for the VAT documents, duty for the others.</returns>
    public static string CategoryOf(string documentType) =>
        string.Equals(documentType, CustomsAssessmentDocumentTypes.Vat, StringComparison.Ordinal)
        || string.Equals(documentType, CustomsAssessmentDocumentTypes.RefundVat, StringComparison.Ordinal)
            ? CustomsChargeCategories.ImportVat
            : CustomsChargeCategories.Duty;

    /// <summary>Gets what a decision adds to the costs; a refund is negative.</summary>
    /// <param name="decision">The decision.</param>
    /// <returns>The amount.</returns>
    public static decimal SignedAmount(CustomsAssessmentSummaryDto decision)
    {
        ArgumentNullException.ThrowIfNull(decision);
        var amount = Round(string.Equals(CategoryOf(decision.DocumentType), CustomsChargeCategories.ImportVat, StringComparison.Ordinal) ? decision.VatAmount : decision.DutyAmount);
        var refund = string.Equals(decision.DocumentType, CustomsAssessmentDocumentTypes.RefundCustomsDuties, StringComparison.Ordinal)
            || string.Equals(decision.DocumentType, CustomsAssessmentDocumentTypes.RefundVat, StringComparison.Ordinal);
        return refund ? -amount : amount;
    }

    /// <summary>Compares the duty and VAT billed with those assessed.</summary>
    /// <param name="charges">The charges of the dossier.</param>
    /// <param name="latest">The latest decisions of the dossier.</param>
    /// <returns>The comparison.</returns>
    public static CustomsBillingCheckDto BillingCheck(IReadOnlyList<CustomsDossierCharge> charges, IReadOnlyList<CustomsAssessmentSummaryDto> latest)
    {
        ArgumentNullException.ThrowIfNull(charges);
        ArgumentNullException.ThrowIfNull(latest);
        var lines = new List<CustomsBillingCheckLineDto>();
        foreach (var category in new[] { CustomsChargeCategories.Duty, CustomsChargeCategories.ImportVat })
        {
            var assessed = latest.Where(d => !d.AmountNotCharged && string.Equals(CategoryOf(d.DocumentType), category, StringComparison.Ordinal)).Sum(SignedAmount);
            var billed = charges.Where(c => IsRevenue(c) && string.Equals(c.Category, category, StringComparison.Ordinal)).Sum(c => c.Amount);
            lines.Add(new CustomsBillingCheckLineDto(category, Round(assessed), Round(billed), Round(billed - assessed), billed == assessed));
        }

        return new CustomsBillingCheckDto(lines.TrueForAll(l => l.Matches), lines);
    }

    /// <summary>Determines whether a charge is a cost.</summary>
    /// <param name="charge">The charge.</param>
    /// <returns><see langword="true"/> for a cost.</returns>
    public static bool IsCost(CustomsDossierCharge charge)
    {
        ArgumentNullException.ThrowIfNull(charge);
        return string.Equals(charge.Kind, CustomsChargeKinds.Cost, StringComparison.Ordinal);
    }

    /// <summary>Determines whether a charge is a revenue.</summary>
    /// <param name="charge">The charge.</param>
    /// <returns><see langword="true"/> for a revenue.</returns>
    public static bool IsRevenue(CustomsDossierCharge charge)
    {
        ArgumentNullException.ThrowIfNull(charge);
        return string.Equals(charge.Kind, CustomsChargeKinds.Revenue, StringComparison.Ordinal);
    }

    /// <summary>Rounds money to two decimals, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
