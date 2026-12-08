// <copyright file="FatturaPaCongruityValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// The semantic and fiscal congruity rules SDI applies after the schema check. Codes are the official SDI codes where
/// one exists. The duplicate check (00404) needs the envelopes and is done by the caller.
/// </summary>
public static class FatturaPaCongruityValidator
{
    private const decimal Tolerance = 0.011m;
    private const decimal LineRelativeTolerance = 0.0001m;
    private const decimal TotalAbsoluteTolerance = 1m;
    private const decimal TotalRelativeTolerance = 0.01m;
    private const string PublicAdministrationFormat = "FPA12";
    private const string Italy = "IT";

    private static readonly string[] Natures =
        ["N1", "N2.1", "N2.2", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4", "N5", "N6.1", "N6.2", "N6.3", "N6.4", "N6.5", "N6.6", "N6.7", "N6.8", "N6.9", "N7"];

    private static readonly string[] SelfInvoiceTypes = ["TD16", "TD17", "TD18", "TD19"];

    /// <summary>
    /// Checks a file.
    /// </summary>
    /// <param name="xml">The file.</param>
    /// <returns>The findings.</returns>
    public static SdiValidationResult Validate(string xml)
    {
        var result = new SdiValidationResult();
        if (FatturaPaDocumentLoader.TryLoad(xml)?.Root is not { } root)
        {
            result.Error("XML_NOT_WELL_FORMED");
            return result;
        }

        var format = Text(root, "FormatoTrasmissione");
        CheckTransmission(root, format, result);
        CheckIdentities(root, result);
        CheckLines(root, result);
        CheckSummaries(root, result);
        CheckTotal(root, result);
        CheckDocumentRules(root, format, result);
        return result;
    }

    private static IEnumerable<XElement> All(XContainer node, string name) =>
        node.Descendants().Where(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));

    private static XElement? Child(XElement? node, string name) =>
        node?.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));

    private static string ChildText(XElement? node, params string[] path)
    {
        var current = node;
        foreach (var name in path)
        {
            current = Child(current, name);
        }

        return current?.Value.Trim() ?? string.Empty;
    }

    private static string Text(XContainer node, string name) => FatturaPaDocumentLoader.Text(node, name) ?? string.Empty;

    private static decimal Number(string text) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    private static string RateKey(decimal rate, string nature) => rate.ToString("0.00", CultureInfo.InvariantCulture) + "|" + nature;

    private static void CheckTransmission(XElement root, string format, SdiValidationResult result)
    {
        var data = All(root, "DatiTrasmissione").FirstOrDefault();
        var code = ChildText(data, "CodiceDestinatario");
        var pec = ChildText(data, "PECDestinatario");
        var expected = string.Equals(format, PublicAdministrationFormat, StringComparison.Ordinal) ? 6 : 7;

        if (code.Length != expected)
        {
            result.Error("00311", "DatiTrasmissione/CodiceDestinatario", ("expected_length", expected), ("format", format));
        }

        var generic = string.Equals(code, "0000000", StringComparison.Ordinal);
        if (pec.Length > 0 && !generic)
        {
            result.Error("00426", "DatiTrasmissione/PECDestinatario");
        }

        if (string.Equals(format, "FPR12", StringComparison.Ordinal) && generic && pec.Length == 0)
        {
            result.Warning("00427", "DatiTrasmissione/CodiceDestinatario");
        }

        var country = ChildText(data, "IdTrasmittente", "IdPaese");
        var transmitter = ChildText(data, "IdTrasmittente", "IdCodice");
        if (string.Equals(country, Italy, StringComparison.Ordinal)
            && transmitter.Length > 0
            && !ItalianTaxCodes.IsValidVatNumber(transmitter)
            && !ItalianTaxCodes.IsValidFiscalCode(transmitter))
        {
            result.Error("00305", "IdTrasmittente/IdCodice", ("value", transmitter));
        }
    }

    private static void CheckIdentities(XElement root, SdiValidationResult result)
    {
        foreach (var party in new[] { "CedentePrestatore", "CessionarioCommittente" })
        {
            var data = Child(All(root, party).FirstOrDefault(), "DatiAnagrafici");
            var country = ChildText(data, "IdFiscaleIVA", "IdPaese");
            var vat = ChildText(data, "IdFiscaleIVA", "IdCodice");
            var fiscalCode = ChildText(data, "CodiceFiscale");

            if (string.Equals(country, Italy, StringComparison.Ordinal) && vat.Length > 0 && !ItalianTaxCodes.IsValidVatNumber(vat))
            {
                result.Error("00301", party + "/IdFiscaleIVA/IdCodice", ("value", vat));
            }

            if (fiscalCode.Length > 0 && !ItalianTaxCodes.IsValidFiscalCode(fiscalCode))
            {
                result.Error("00306", party + "/CodiceFiscale", ("value", fiscalCode));
            }

            if (string.Equals(party, "CessionarioCommittente", StringComparison.Ordinal) && vat.Length == 0 && fiscalCode.Length == 0)
            {
                result.Error("00312", party + "/DatiAnagrafici", ("reason", "IdFiscaleIVA and CodiceFiscale are both missing"));
            }
        }
    }

    private static void CheckLines(XElement root, SdiValidationResult result)
    {
        foreach (var line in All(root, "DettaglioLinee"))
        {
            var path = $"DettaglioLinee[{ChildText(line, "NumeroLinea")}]";
            var quantity = ChildText(line, "Quantita");
            var total = Number(ChildText(line, "PrezzoTotale"));
            var expected = Number(ChildText(line, "PrezzoUnitario")) * (quantity.Length == 0 ? 1m : Number(quantity));
            expected = line.Elements()
                .Where(e => string.Equals(e.Name.LocalName, "ScontoMaggiorazione", StringComparison.Ordinal))
                .Aggregate(expected, Adjust);

            if (Math.Abs(expected - total) > Math.Max(Tolerance, LineRelativeTolerance * Math.Abs(expected)))
            {
                result.Error("00423", path + "/PrezzoTotale", ("expected", Math.Round(expected, 2, MidpointRounding.AwayFromZero)), ("actual", total));
            }

            CheckRateAndNature(Number(ChildText(line, "AliquotaIVA")), ChildText(line, "Natura"), path, result);
        }
    }

    private static decimal Adjust(decimal amount, XElement adjustment)
    {
        var sign = string.Equals(ChildText(adjustment, "Tipo"), "MG", StringComparison.Ordinal) ? 1m : -1m;
        var percentage = ChildText(adjustment, "Percentuale");
        var value = percentage.Length > 0 ? amount * Number(percentage) / 100m : Number(ChildText(adjustment, "Importo"));
        return amount + (sign * value);
    }

    private static void CheckRateAndNature(decimal rate, string nature, string path, SdiValidationResult result)
    {
        if (rate == 0m && !Natures.Contains(nature, StringComparer.Ordinal))
        {
            result.Error("00400", path + "/Natura", ("value", nature));
        }

        if (rate > 0m && nature.Length > 0)
        {
            result.Error("00401", path + "/Natura", ("value", nature), ("rate", rate));
        }
    }

    private static void CheckSummaries(XElement root, SdiValidationResult result)
    {
        foreach (var goods in All(root, "DatiBeniServizi"))
        {
            var lines = goods.Elements()
                .Where(e => string.Equals(e.Name.LocalName, "DettaglioLinee", StringComparison.Ordinal))
                .GroupBy(e => RateKey(Number(ChildText(e, "AliquotaIVA")), ChildText(e, "Natura")), StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.Sum(e => Number(ChildText(e, "PrezzoTotale"))), StringComparer.Ordinal);

            foreach (var summary in goods.Elements().Where(e => string.Equals(e.Name.LocalName, "DatiRiepilogo", StringComparison.Ordinal)))
            {
                CheckSummary(summary, lines, result);
            }
        }
    }

    private static void CheckSummary(XElement summary, Dictionary<string, decimal> lines, SdiValidationResult result)
    {
        var rate = Number(ChildText(summary, "AliquotaIVA"));
        var nature = ChildText(summary, "Natura");
        var taxable = Number(ChildText(summary, "ImponibileImporto"));
        var tax = Number(ChildText(summary, "Imposta"));
        var rounding = Number(ChildText(summary, "Arrotondamento"));
        var path = $"DatiRiepilogo[{RateKey(rate, nature)}]";

        CheckRateAndNature(rate, nature, path, result);
        if (rate == 0m && ChildText(summary, "RiferimentoNormativo").Length == 0)
        {
            result.Warning("00430", path + "/RiferimentoNormativo");
        }

        var sum = lines.GetValueOrDefault(RateKey(rate, nature));
        if (Math.Abs(sum - taxable) > Tolerance && Math.Abs(sum - taxable - rounding) > Tolerance)
        {
            result.Error("00422", path + "/ImponibileImporto", ("expected", Math.Round(sum, 2, MidpointRounding.AwayFromZero)), ("actual", taxable));
        }

        var expectedTax = Math.Round(taxable * rate / 100m, 2, MidpointRounding.AwayFromZero);
        if (Math.Abs(expectedTax - tax) > Tolerance)
        {
            result.Error("00424", path + "/Imposta", ("expected", expectedTax), ("actual", tax));
        }
    }

    /// <summary>
    /// A warning only: a pension fund, a rounding or a split payment legitimately move the total.
    /// </summary>
    /// <param name="root">The document element.</param>
    /// <param name="result">The outcome collected so far.</param>
    private static void CheckTotal(XElement root, SdiValidationResult result)
    {
        var general = All(root, "DatiGeneraliDocumento").FirstOrDefault();
        var declared = ChildText(general, "ImportoTotaleDocumento");
        if (declared.Length == 0)
        {
            return;
        }

        var sum = Number(ChildText(general, "Arrotondamento")) + Number(ChildText(general, "DatiBollo", "ImportoBollo"))
            + All(root, "DatiRiepilogo").Sum(s => Number(ChildText(s, "ImponibileImporto")) + Number(ChildText(s, "Imposta")));
        var difference = Math.Abs(sum - Number(declared));
        if (difference > TotalAbsoluteTolerance && difference > TotalRelativeTolerance * Math.Abs(sum))
        {
            result.Warning(
                "00419",
                "DatiGeneraliDocumento/ImportoTotaleDocumento",
                ("expected", Math.Round(sum, 2, MidpointRounding.AwayFromZero)),
                ("actual", Number(declared)));
        }
    }

    private static void CheckDocumentRules(XElement root, string format, SdiValidationResult result)
    {
        var type = Text(root, "TipoDocumento");
        if (string.Equals(format, PublicAdministrationFormat, StringComparison.Ordinal))
        {
            if (!All(root, "CodiceCIG").Any())
            {
                result.Warning("PA_CIG_EXPECTED", "DatiGenerali/DatiOrdineAcquisto/CodiceCIG");
            }

            foreach (var summary in All(root, "DatiRiepilogo"))
            {
                if (Number(ChildText(summary, "Imposta")) > 0m && !string.Equals(ChildText(summary, "EsigibilitaIVA"), "S", StringComparison.Ordinal))
                {
                    result.Warning("SPLIT_PAYMENT_EXPECTED", "DatiRiepilogo/EsigibilitaIVA");
                }
            }
        }

        if (SelfInvoiceTypes.Contains(type, StringComparer.Ordinal))
        {
            CheckSelfInvoice(root, result);
        }

        if (string.Equals(type, "TD24", StringComparison.Ordinal) && !All(root, "DatiDDT").Any())
        {
            result.Error("DEFERRED_INVOICE_DDT_REQUIRED", "DatiGenerali/DatiDDT");
        }
    }

    private static void CheckSelfInvoice(XElement root, SdiValidationResult result)
    {
        if (!string.Equals(Text(root, "SoggettoEmittente"), "CC", StringComparison.Ordinal))
        {
            result.Error("SELF_INVOICE_ISSUER_REQUIRED", "SoggettoEmittente");
        }

        var seller = All(root, "CedentePrestatore").Select(p => Text(p, "IdCodice")).FirstOrDefault() ?? string.Empty;
        var buyer = All(root, "CessionarioCommittente").Select(p => Text(p, "IdCodice")).FirstOrDefault() ?? string.Empty;
        if (seller.Length > 0 && string.Equals(seller, buyer, StringComparison.Ordinal))
        {
            result.Error("SELF_INVOICE_PARTIES_IDENTICAL", "CedentePrestatore");
        }
    }
}
