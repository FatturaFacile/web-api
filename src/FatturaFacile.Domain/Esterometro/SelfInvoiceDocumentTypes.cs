// <copyright file="SelfInvoiceDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Esterometro;

/// <summary>
/// The FatturaPA document types of the self-invoices and integrations (Laravel "SelfInvoiceDocumentType"). Buyer-issued types
/// (TD16 to TD20, TD28) swap the parties; the same-party types (TD21, TD27) are issued by the company to itself.
/// </summary>
public static class SelfInvoiceDocumentTypes
{
    /// <summary>Integration of a domestic reverse charge invoice.</summary>
    public const string Td16 = "TD16";

    /// <summary>Integration or self-invoice for services bought abroad.</summary>
    public const string Td17 = "TD17";

    /// <summary>Integration for an intra-community purchase of goods.</summary>
    public const string Td18 = "TD18";

    /// <summary>Integration or self-invoice for goods under article 17, paragraph 2.</summary>
    public const string Td19 = "TD19";

    /// <summary>Self-invoice that regularizes an omitted or irregular invoice.</summary>
    public const string Td20 = "TD20";

    /// <summary>Self-invoice for the splafonamento.</summary>
    public const string Td21 = "TD21";

    /// <summary>Invoice for self-consumption or free transfers.</summary>
    public const string Td27 = "TD27";

    /// <summary>Purchases from San Marino.</summary>
    public const string Td28 = "TD28";

    /// <summary>The code of the issuer when it is the buyer.</summary>
    public const string BuyerIssuer = "CC";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Td16, Td17, Td18, Td19, Td20, Td21, Td27, Td28];

    /// <summary>Gets the description of a type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The description.</returns>
    public static string Description(string type) => type switch
    {
        Td16 => "Integrazione fattura reverse charge interno",
        Td17 => "Integrazione/autofattura per acquisto servizi dall'estero",
        Td18 => "Integrazione per acquisto di beni intracomunitari",
        Td19 => "Integrazione/autofattura per acquisto di beni ex art.17 c.2 DPR 633/72",
        Td20 => "Autofattura per regolarizzazione e integrazione delle fatture (art.6 c.8 d.lgs. 471/97)",
        Td21 => "Autofattura per splafonamento",
        Td27 => "Fattura per autoconsumo o per cessioni gratuite senza rivalsa",
        Td28 => "Acquisti da San Marino con IVA / senza addebito d'imposta",
        _ => type,
    };

    /// <summary>Gets the legal reference of a type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The reference.</returns>
    public static string LegalReference(string type) => type switch
    {
        Td16 => "Art. 17 c.5-6 DPR 633/72 (Reverse charge interno)",
        Td17 => "Art. 17 c.2 / Art. 7-ter DPR 633/72 (Servizi da soggetto estero)",
        Td18 => "Art. 38 DL 331/93 (Acquisto intracomunitario di beni)",
        Td19 => "Art. 17 c.2 DPR 633/72 (Beni già in Italia da soggetto estero)",
        Td20 => "Art. 6 c.8 e 9-bis D.Lgs. 471/97 (Regolarizzazione autofattura)",
        Td21 => "Art. 1 c.1 lett. c) DL 746/83 (Splafonamento del plafond esportatore abituale)",
        Td27 => "Art. 2 c.2 n.5 e art. 3 c.3 DPR 633/72 (Autoconsumo e cessioni gratuite)",
        Td28 => "DM 21/06/2021 (Acquisti da San Marino)",
        _ => string.Empty,
    };

    /// <summary>Gets the nature of the transaction a type usually integrates.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The nature.</returns>
    public static string DefaultTransactionNature(string type) => type switch
    {
        Td16 => TransactionNatures.DomesticRc,
        Td17 => TransactionNatures.Services,
        Td18 => TransactionNatures.Goods,
        Td19 => TransactionNatures.GoodsInItaly,
        Td20 => TransactionNatures.Regularization,
        Td21 => TransactionNatures.Splafonamento,
        Td27 => TransactionNatures.SelfConsumption,
        Td28 => TransactionNatures.SanMarino,
        _ => TransactionNatures.Services,
    };

    /// <summary>Tells whether the company is both cedente and cessionario (TD21, TD27): no supplier is needed.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a same-party type.</returns>
    public static bool IsSameParty(string type) => type switch
    {
        Td21 or Td27 => true,
        _ => false,
    };

    /// <summary>Tells whether the element SoggettoEmittente is written: a same-party document is issued by the cedente itself.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when it is written.</returns>
    public static bool WritesSoggettoEmittente(string type) => !IsSameParty(type);

    /// <summary>Tells whether the type applies to a foreign supplier only.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for TD17, TD18 and TD19.</returns>
    public static bool RequiresForeignSupplier(string type) => type switch
    {
        Td17 or Td18 or Td19 => true,
        _ => false,
    };

    /// <summary>
    /// Tells whether the document goes in the sales register (article 23). TD20 does not: its VAT is paid with the F24 and only
    /// deducted afterwards in the purchase register.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when it is registered in the sales register.</returns>
    public static bool PostsSalesRegisterEntry(string type) => !string.Equals(type, Td20, StringComparison.Ordinal);

    /// <summary>Tells whether the document goes in the purchase register (article 25); same-party documents never do.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when it is registered in the purchase register.</returns>
    public static bool PostsPurchaseRegisterEntry(string type) => !IsSameParty(type);
}
