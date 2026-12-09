// <copyright file="FiscalDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The FatturaPA document types (TipoDocumentoType of the schema v1.2.3; Laravel "TipoDocumento"): their descriptions and
/// the rules that decide which ones the tenant issues as buyer (self-invoices and integrations).
/// </summary>
public static class FiscalDocumentTypes
{
    /// <summary>
    /// The series self-invoices are numbered on.
    /// </summary>
    public const string SelfInvoiceSeries = "self_invoice";

    private static readonly Dictionary<string, string> Descriptions = new(StringComparer.Ordinal)
    {
        ["TD01"] = "Fattura",
        ["TD02"] = "Acconto / anticipo su fattura",
        ["TD03"] = "Acconto / anticipo su parcella",
        ["TD04"] = "Nota di credito",
        ["TD05"] = "Nota di debito",
        ["TD06"] = "Parcella",
        ["TD16"] = "Integrazione fattura reverse charge interno",
        ["TD17"] = "Integrazione/autofattura per acquisto servizi dall'estero",
        ["TD18"] = "Integrazione per acquisto di beni intracomunitari",
        ["TD19"] = "Integrazione/autofattura per acquisto di beni ex art.17 c.2 DPR 633/72",
        ["TD20"] = "Autofattura per regolarizzazione e integrazione delle fatture",
        ["TD21"] = "Autofattura per splafonamento",
        ["TD22"] = "Estrazione beni da Deposito IVA",
        ["TD23"] = "Estrazione beni da Deposito IVA con versamento dell'IVA",
        ["TD24"] = "Fattura differita di cui all'art.21, comma 4, terzo periodo lett. a) DPR 633/72",
        ["TD25"] = "Fattura differita di cui all'art.21, comma 4, terzo periodo lett. b) DPR 633/72",
        ["TD26"] = "Cessione di beni ammortizzabili e per passaggi interni (ex art.36 DPR 633/72)",
        ["TD27"] = "Fattura per autoconsumo o per cessioni gratuite senza rivalsa",
        ["TD28"] = "Acquisti da San Marino con IVA (fattura cartacea)",
        ["TD29"] = "Comunicazione per omessa o irregolare fatturazione da parte del cedente/prestatore italiano",
    };

    private static readonly string[] SwapParties = ["TD16", "TD17", "TD18", "TD19", "TD20", "TD22", "TD23", "TD28", "TD29"];

    private static readonly string[] SameParty = ["TD21", "TD27"];

    private static readonly string[] Integrations = ["TD16", "TD17", "TD18", "TD19", "TD22"];

    /// <summary>
    /// Gets every document type code, in schema order.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [.. Descriptions.Keys];

    /// <summary>
    /// Determines whether a code is a FatturaPA document type.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when the code is known.</returns>
    public static bool IsKnown(string? code) => code is not null && Descriptions.ContainsKey(code);

    /// <summary>
    /// Gets the Italian description of a document type.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns>The description.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The code is not a document type.</exception>
    public static string Describe(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return Descriptions.TryGetValue(code, out var description)
            ? description
            : throw new ArgumentOutOfRangeException(nameof(code), code, "The document type is not valid.");
    }

    /// <summary>
    /// Determines whether the tenant issues the document as buyer: the supplier is the seller and the tenant the buyer.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when the parties are swapped.</returns>
    public static bool SwapsParties(string code) => SwapParties.Contains(code, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether the document records VAT on an operation and never opens a receivable.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for a self-invoice or an integration.</returns>
    public static bool IsSelfInvoice(string code) => SwapsParties(code) || SameParty.Contains(code, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a self-invoice integrates a purchase: its VAT is both recoverable and due (Laravel
    /// "SelfInvoiceLedgerTreatment::Integration").
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for TD16 to TD19 and TD22.</returns>
    public static bool IsIntegration(string? code) => code is not null && Integrations.Contains(code, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a self-invoice states VAT the company owes and cannot recover (Laravel
    /// "SelfInvoiceLedgerTreatment::VatCost").
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for TD21 and TD27.</returns>
    public static bool IsVatCost(string? code) => code is not null && SameParty.Contains(code, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether the document can be derived from a received supplier invoice.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when it can start from a received invoice.</returns>
    public static bool CanStartFromPassiveInvoice(string code) => SwapsParties(code) || string.Equals(code, "TD21", StringComparison.Ordinal);

    /// <summary>
    /// Gets the numbering series of a document type: self-invoices have their own, apart from the sales invoices.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns>The series.</returns>
    public static string SeriesOf(string code) => IsSelfInvoice(code) ? SelfInvoiceSeries : DocumentTypes.Invoice;
}
