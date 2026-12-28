// <copyright file="CustomsCertificateLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>The captions of the printed certificate; they follow its language pair, not the language of the user.</summary>
public static class CustomsCertificateLabels
{
    private static readonly string[] Languages = ["it", "en", "de", "fr"];

    private static readonly Dictionary<string, string[]> Texts = new(StringComparer.Ordinal)
    {
        ["title_" + CustomsOriginCertificateTypes.Eur1] = ["Certificato di circolazione EUR.1", "Movement certificate EUR.1", "Warenverkehrsbescheinigung EUR.1", "Certificat de circulation EUR.1"],
        ["title_" + CustomsOriginCertificateTypes.EurMed] = ["Certificato di circolazione EUR-MED", "Movement certificate EUR-MED", "Warenverkehrsbescheinigung EUR-MED", "Certificat de circulation EUR-MED"],
        ["title_" + CustomsOriginCertificateTypes.Atr] = ["Certificato di circolazione A.TR", "Movement certificate A.TR", "Warenverkehrsbescheinigung A.TR", "Certificat de circulation A.TR"],
        ["number"] = ["N. certificato", "Certificate No", "Bescheinigung Nr.", "Certificat n\u00B0"],
        ["exporter"] = ["1. Esportatore", "1. Exporter", "1. Ausf\u00FChrer", "1. Exportateur"],
        ["consignee"] = ["3. Destinatario", "3. Consignee", "3. Empf\u00E4nger", "3. Destinataire"],
        ["origin_country"] = ["4. Paese di origine", "4. Country of origin", "4. Ursprungsland", "4. Pays d'origine"],
        ["destination_country"] = ["5. Paese di destinazione", "5. Country of destination", "5. Bestimmungsland", "5. Pays de destination"],
        ["transport"] = ["6. Trasporto", "6. Transport details", "6. Bef\u00F6rderungsangaben", "6. Transport"],
        ["remarks"] = ["7. Osservazioni", "7. Remarks", "7. Bemerkungen", "7. Observations"],
        ["goods"] = ["8. Merci", "8. Goods", "8. Waren", "8. Marchandises"],
        ["hs_code"] = ["Voce SA", "HS code", "HS-Code", "Code SH"],
        ["criterion"] = ["Criterio di origine", "Origin criterion", "Ursprungskriterium", "Crit\u00E8re d'origine"],
        ["quantity"] = ["Quantit\u00E0", "Quantity", "Menge", "Quantit\u00E9"],
        ["gross"] = ["9. Peso lordo kg", "9. Gross mass kg", "9. Rohmasse kg", "9. Masse brute kg"],
        ["value"] = ["Valore", "Value", "Wert", "Valeur"],
        ["invoice"] = ["10. Fattura", "10. Invoice", "10. Rechnung", "10. Facture"],
        ["authority"] = ["11. Autorit\u00E0 di rilascio (visto doganale)", "11. Issuing authority (customs endorsement)", "11. Ausstellende Beh\u00F6rde (Zollvermerk)", "11. Autorit\u00E9 de d\u00E9livrance (visa de la douane)"],
        ["place_date"] = ["Luogo e data", "Place and date", "Ort und Datum", "Lieu et date"],
        ["valid_until"] = ["Valido fino al", "Valid until", "G\u00FCltig bis", "Valable jusqu'au"],
        ["declaration"] = ["12. Dichiarazione dell'esportatore", "12. Declaration by the exporter", "12. Erkl\u00E4rung des Ausf\u00FChrers", "12. D\u00E9claration de l'exportateur"],
        ["declaration_text"] =
        [
            "Il sottoscritto dichiara che le merci sopra descritte soddisfano le condizioni richieste per il rilascio del presente certificato.",
            "The undersigned declares that the goods described above meet the conditions required for the issue of this certificate.",
            "Der Unterzeichnete erkl\u00E4rt, dass die oben bezeichneten Waren die f\u00FCr die Ausstellung dieser Bescheinigung erforderlichen Voraussetzungen erf\u00FCllen.",
            "Le soussign\u00E9 d\u00E9clare que les marchandises d\u00E9sign\u00E9es ci-dessus remplissent les conditions requises pour l'obtention du pr\u00E9sent certificat.",
        ],
        ["agreement"] = ["Accordo", "Agreement", "Abkommen", "Accord"],
        ["status_" + CustomsOriginCertificateStatuses.Cancelled] = ["ANNULLATO", "CANCELLED", "ANNULLIERT", "ANNUL\u00C9"],
        ["status_" + CustomsOriginCertificateStatuses.Replaced] = ["SOSTITUITO", "REPLACED", "ERSETZT", "REMPLAC\u00C9"],
        ["replaces"] = ["Sostituisce il certificato", "Replaces certificate", "Ersetzt Bescheinigung", "Remplace le certificat"],
        ["identifier"] = ["EORI / UID / esportatore autorizzato", "EORI / UID / authorised exporter", "EORI / UID / erm\u00E4chtigter Ausf\u00FChrer", "EORI / IDE / exportateur autoris\u00E9"],
    };

    /// <summary>Gets a caption in both languages of a pair, "first / second".</summary>
    /// <param name="pair">The language pair, one of <see cref="CustomsDocumentLabels.Pairs"/>.</param>
    /// <param name="key">Which caption.</param>
    /// <returns>The caption.</returns>
    public static string Both(string pair, string key)
    {
        ArgumentNullException.ThrowIfNull(pair);
        ArgumentNullException.ThrowIfNull(key);
        var (first, second) = CustomsDocumentLabels.Pairs[pair];
        var left = Texts[key][Array.IndexOf(Languages, first)];
        var right = Texts[key][Array.IndexOf(Languages, second)];
        return string.Equals(left, right, StringComparison.Ordinal) ? left : left + " / " + right;
    }
}
