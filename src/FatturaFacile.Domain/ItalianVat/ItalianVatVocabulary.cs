// <copyright file="ItalianVatVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The closed vocabularies of the Italian VAT module (Laravel "74_ItalianVat"): register types, document kinds, VAT natures,
/// non-deductibility reasons, goods movement types and the sources of the register lines.
/// </summary>
public static class ItalianVatVocabulary
{
    /// <summary>The sales register.</summary>
    public const string Sales = "sales";

    /// <summary>The purchases register.</summary>
    public const string Purchases = "purchases";

    /// <summary>The daily receipts (corrispettivi) register.</summary>
    public const string Receipts = "receipts";

    /// <summary>The register of the goods held on account of third parties.</summary>
    public const string ThirdPartyGoods = "third_party_goods";

    /// <summary>The document kind of an ordinary invoice.</summary>
    public const string KindOrdinary = "ordinary";

    /// <summary>The document kind of a credit note, which is stored with negative amounts.</summary>
    public const string KindCreditNote = "credit_note";

    /// <summary>The reason of VAT that is not deductible because of the pro-rata.</summary>
    public const string ReasonProRata = "pro_rata";

    /// <summary>The reason of VAT that is not deductible for a cause that is not named.</summary>
    public const string ReasonOther = "other";

    /// <summary>The source of a line that reverses another line.</summary>
    public const string SourceRegisterEntry = "vat_register_entry";

    /// <summary>The source of a line recorded from a closed day of corrispettivi.</summary>
    public const string SourceCorrispettivo = "daily_corrispettivo";

    /// <summary>The source type of the lines written by a ventilation of the takings.</summary>
    public const string SourceVentilation = "vat_ventilation";

    /// <summary>The movement type of the goods that enter the custody; every other type takes them out.</summary>
    public const string MovementReceived = "received";

    /// <summary>Gets the register types.</summary>
    public static IReadOnlyList<string> RegisterTypes { get; } = [Sales, Purchases, Receipts, ThirdPartyGoods];

    /// <summary>Gets the document kinds.</summary>
    public static IReadOnlyList<string> DocumentKinds { get; } = [KindOrdinary, "deferred", KindCreditNote, "debit_note", "self_invoice", "reverse_charge"];

    /// <summary>Gets the natures of the operations without VAT.</summary>
    public static IReadOnlyList<string> Natures { get; } =
    [
        "N1", "N2.1", "N2.2", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4", "N5",
        "N6.1", "N6.2", "N6.3", "N6.4", "N6.5", "N6.6", "N6.7", "N6.8", "N6.9", "N7",
    ];

    /// <summary>Gets the reasons of non-deductible VAT.</summary>
    public static IReadOnlyList<string> NonDeductibleReasons { get; } = [ReasonProRata, "art_19_bis_1", ReasonOther];

    /// <summary>Gets the types of the movements of third-party goods.</summary>
    public static IReadOnlyList<string> GoodsMovementTypes { get; } = [MovementReceived, "returned", "processed", "sold"];
}
