// <copyright file="ItalianVatSectionDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// The standard sectionals a tenant starts with.
/// </summary>
public static class ItalianVatSectionDefaults
{
    /// <summary>
    /// Builds the standard sectionals.
    /// </summary>
    /// <returns>New sectionals, not yet stored.</returns>
    public static IReadOnlyList<ItalianVatSection> Create() =>
    [
        Section(ItalianVatVocabulary.Sales, "VEN", "Sales invoices", "ordinary"),
        Section(ItalianVatVocabulary.Sales, "VEN-DIF", "Deferred sales invoices", "deferred"),
        Section(ItalianVatVocabulary.Sales, "VEN-NC", "Sales credit and debit notes", "credit_note"),
        Section(ItalianVatVocabulary.Sales, "VEN-AUT", "Self-invoices", "self_invoice"),
        Section(ItalianVatVocabulary.Purchases, "ACQ", "Purchase invoices", "ordinary"),
        Section(ItalianVatVocabulary.Purchases, "ACQ-NC", "Purchase credit and debit notes", "credit_note"),
        Section(ItalianVatVocabulary.Purchases, "ACQ-RC", "Reverse charge purchases", "reverse_charge"),
        Section(ItalianVatVocabulary.Receipts, "COR", "Daily receipts", documentKind: null),
        Section(ItalianVatVocabulary.ThirdPartyGoods, "MCT", "Goods on account of third parties", documentKind: null),
    ];

    private static ItalianVatSection Section(string registerType, string code, string name, string? documentKind)
    {
        var section = new ItalianVatSection(registerType, code, documentKind);
        section.Revise(name, isActive: true);
        return section;
    }
}
