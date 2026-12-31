// <copyright file="VatDepotCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// Taxable base, VAT and document type of the extraction of goods from an IVA warehouse (Art. 50-bis, para. 4, DL 331/1993).
/// </summary>
public static class VatDepotCalculator
{
    /// <summary>The VAT nature of an extraction without VAT.</summary>
    public const string ZeroRateNature = "N3.5";

    /// <summary>Adds the services rendered in the warehouse to the goods and applies the VAT.</summary>
    /// <param name="goodsValue">The value of the goods.</param>
    /// <param name="servicesValue">The value of the storage and processing services.</param>
    /// <param name="vatRatePercent">The VAT rate.</param>
    /// <returns>The taxable base, the VAT and their total.</returns>
    public static (decimal Base, decimal VatAmount, decimal Total) Extraction(decimal goodsValue, decimal servicesValue, decimal vatRatePercent)
    {
        var taxable = Round(goodsValue + servicesValue);
        var vat = Round(taxable * vatRatePercent / 100m);
        return (taxable, vat, Round(taxable + vat));
    }

    /// <summary>TD22 leaves the VAT to the periodic settlement; TD23 pays it with an F24 before the extraction.</summary>
    /// <param name="movementType">The movement type.</param>
    /// <returns>The SdI document type.</returns>
    public static string DocumentTypeOf(string movementType) => movementType switch
    {
        BondedWarehouseVocabulary.ExtractionTd23 => BondedWarehouseVocabulary.SdiTd23,
        BondedWarehouseVocabulary.ExtractionTd22 or BondedWarehouseVocabulary.ExtractionLetterOfIntent => BondedWarehouseVocabulary.SdiTd22,
        _ => BondedWarehouseVocabulary.SdiNone,
    };

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
