// <copyright file="CustomsDocumentLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>
/// The captions of the bilingual customs documents. They belong to the printed document and follow its language pair, not
/// the language of the user (Laravel "CustomsDocumentService").
/// </summary>
public static class CustomsDocumentLabels
{
    /// <summary>The pair used when none is asked for.</summary>
    public const string DefaultPair = "it_en";

    private static readonly string[] Languages = ["it", "en", "de", "fr"];

    private static readonly Dictionary<string, string[]> Texts = new(StringComparer.Ordinal)
    {
        ["title"] = ["Fattura commerciale / pro-forma per la dogana", "Commercial / pro-forma invoice for customs", "Handels- / Proforma-Rechnung f\u00FCr den Zoll", "Facture commerciale / pro forma pour la douane"],
        ["exporter"] = ["Esportatore", "Exporter", "Exporteur", "Exportateur"],
        ["importer"] = ["Importatore / destinatario", "Importer / consignee", "Importeur / Empf\u00E4nger", "Importateur / destinataire"],
        ["identification"] = ["EORI / UID", "EORI / UID", "EORI / UID", "EORI / IDE"],
        ["incoterms"] = ["Resa (Incoterms)", "Terms of delivery (Incoterms)", "Lieferbedingung (Incoterms)", "Condition de livraison (Incoterms)"],
        ["invoice"] = ["Fattura n.", "Invoice no.", "Rechnung Nr.", "Facture n\u00B0"],
        ["date"] = ["Data", "Date", "Datum", "Date"],
        ["description"] = ["Descrizione", "Description", "Beschreibung", "D\u00E9signation"],
        ["hs_code"] = ["Voce doganale (HS/TARIC)", "Tariff code (HS/TARIC)", "Zolltarifnummer (HS/TARIC)", "Position tarifaire (SH/TARIC)"],
        ["origin"] = ["Origine", "Origin", "Ursprung", "Origine"],
        ["packages"] = ["Colli", "Packages", "Packst\u00FCcke", "Colis"],
        ["net"] = ["Peso netto kg", "Net kg", "Netto kg", "Poids net kg"],
        ["gross"] = ["Peso lordo kg", "Gross kg", "Brutto kg", "Poids brut kg"],
        ["value"] = ["Valore", "Value", "Wert", "Valeur"],
        ["total_value"] = ["Valore doganale totale", "Total customs value", "Gesamtzollwert", "Valeur en douane totale"],
        ["preferential_origin"] = ["Dichiarazione di origine preferenziale", "Preferential origin declaration", "Pr\u00E4ferenzursprungserkl\u00E4rung", "D\u00E9claration d'origine pr\u00E9f\u00E9rentielle"],
        ["transit_title"] = ["Foglio di controllo transito", "Transit tracking sheet", "Versandkontrollblatt", "Feuille de suivi du transit"],
        ["transit_document"] = ["Documento di transito", "Transit document", "Versandpapier", "Document de transit"],
        ["guarantee"] = ["Riferimento garanzia", "Guarantee reference", "Sicherheitsreferenz", "R\u00E9f\u00E9rence de la garantie"],
        ["departure_office"] = ["Ufficio di partenza", "Office of departure", "Abgangsstelle", "Bureau de d\u00E9part"],
        ["destination_office"] = ["Ufficio di destinazione", "Office of destination", "Bestimmungsstelle", "Bureau de destination"],
        ["deadline"] = ["Termine di presentazione", "Time limit", "Frist", "D\u00E9lai de pr\u00E9sentation"],
        ["discharge"] = ["Stato di svincolo", "Discharge status", "Erledigungsstatus", "Statut de d\u00E9charge"],
        ["discharged"] = ["Svincolato", "Discharged", "Erledigt", "D\u00E9charg\u00E9"],
        ["open"] = ["Aperto", "Open", "Offen", "Ouvert"],
        ["overdue"] = ["Scaduto", "Overdue", "\u00DCberf\u00E4llig", "\u00C9chu"],
        ["border"] = ["Valico di frontiera", "Border crossing", "Grenz\u00FCbergang", "Fronti\u00E8re franchie"],
        ["mrn"] = ["MRN", "MRN", "MRN", "MRN"],
        ["packing_title"] = ["Packing list / lista di colli", "Packing list", "Packliste", "Liste de colisage"],
        ["customs_value"] = ["Valore in dogana", "Customs value", "Zollwert", "Valeur en douane"],
        ["total"] = ["Totale", "Total", "Total", "Total"],
        ["regime"] = ["Regime IVA", "VAT regime", "MWST-Regime", "R\u00E9gime TVA"],
    };

    /// <summary>Gets the language pairs; the first language is always Italian.</summary>
    public static IReadOnlyDictionary<string, (string First, string Second)> Pairs { get; } =
        new Dictionary<string, (string First, string Second)>(StringComparer.Ordinal)
        {
            [DefaultPair] = ("it", "en"),
            ["it_de"] = ("it", "de"),
            ["it_fr"] = ("it", "fr"),
        };

    /// <summary>Gets a caption in both languages of a pair.</summary>
    /// <param name="pair">The language pair, one of <see cref="Pairs"/>.</param>
    /// <param name="key">The caption.</param>
    /// <returns>The caption, "first / second"; once when both are the same.</returns>
    public static string Both(string pair, string key)
    {
        ArgumentNullException.ThrowIfNull(pair);
        ArgumentNullException.ThrowIfNull(key);
        var (first, second) = Pairs[pair];
        var texts = Texts[key];
        var left = texts[Array.IndexOf(Languages, first)];
        var right = texts[Array.IndexOf(Languages, second)];
        return string.Equals(left, right, StringComparison.Ordinal) ? left : left + " / " + right;
    }
}
