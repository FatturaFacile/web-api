// <copyright file="SelfBillingRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.SupplierPortals;
using FatturaFacile.Domain.ValueObjects;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The readable side of a self-billed document: a structured representation (stored as JSON next to the files) and the
/// PDF printed from it, in the language of the document. The Swiss document carries the wording of the credit procedure
/// (Gutschriftsverfahren); the Italian one is a courtesy copy of the FatturaPA file.
/// </summary>
/// <param name="translator">The translations.</param>
/// <param name="pdf">Renders the tables.</param>
public sealed class SelfBillingRenderer(ITranslator translator, ITabularPdfRenderer pdf)
{
    /// <summary>The article of the Swiss VAT act printed in the statutory sentence.</summary>
    public const string SwissLegalArticle = "27";

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    /// <summary>The structured representation of a numbered run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="agreement">The agreement.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="company">The issuer.</param>
    /// <param name="statement">The statement of the procedure.</param>
    /// <returns>The document.</returns>
    public static JsonObject Structured(SelfBillingRun run, SelfBillingAgreement agreement, IReadOnlyList<SelfBillingRunLine> lines, SelfBillingParty supplier, SelfBillingParty company, string statement)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(company);
        var swiss = string.Equals(run.FiscalRegime, SelfBillingVocabulary.Switzerland, StringComparison.Ordinal);
        var totals = SelfBillingMath.Totals(lines.Select(l => (l.VatRate, l.VatNature, l.NetAmount)), agreement.VatLegalReference);
        var (referenceType, reference) = swiss ? SwissReference(run, agreement, supplier) : (null, null);
        return new JsonObject
        {
            ["document_kind"] = swiss ? "SELF_BILLING_CREDIT_NOTE" : "SELF_BILLING_INVOICE",
            ["procedure"] = swiss ? "GUTSCHRIFTSVERFAHREN" : "FATTURAZIONE_PER_CONTO_DEL_FORNITORE",
            ["fiscal_regime"] = run.FiscalRegime,
            ["document_type"] = run.DocumentType,
            ["number"] = run.DocumentNumber,
            ["date"] = Iso(run.DocumentDate),
            ["currency"] = run.Currency,
            ["language"] = run.DocumentLanguage,
            ["period"] = new JsonObject { ["from"] = Iso(run.PeriodFrom), ["to"] = Iso(run.PeriodTo) },
            ["performance_date"] = lines.Count == 0 ? null : Iso(lines.Max(l => l.PerformanceDate)),
            ["agreement"] = new JsonObject { ["number"] = agreement.AgreementNumber, ["signed_on"] = Iso(agreement.AcceptanceSignedOn) },
            ["legal"] = new JsonObject { ["article"] = swiss ? SwissLegalArticle : null, ["statement"] = statement },
            ["supplier"] = Party(supplier),
            ["issuer"] = Party(company),
            ["lines"] = new JsonArray([.. lines.Select(LineNode)]),
            ["vat_breakdown"] = new JsonArray([.. totals.Breakdown.Select(VatNode)]),
            ["totals"] = new JsonObject { ["net"] = SelfBillingMath.Text2(run.TotalNet), ["tax"] = SelfBillingMath.Text2(run.TotalTax), ["gross"] = SelfBillingMath.Text2(run.TotalGross) },
            ["payment"] = new JsonObject
            {
                ["reference_type"] = reference is null ? null : referenceType,
                ["reference"] = reference,
                ["iban"] = supplier.Iban,
                ["qr_iban"] = string.Equals(referenceType, "QRR", StringComparison.Ordinal) ? supplier.QrIban : null,
                ["due_date"] = Iso(run.PaymentDueDate),
            },
        };
    }

    /// <summary>The structured representation as text.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The JSON text.</returns>
    public static string Json(JsonObject document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.ToJsonString(Indented);
    }

    /// <summary>The Swiss credit document as XML: one element per field, repeated rows as Line and VatRate elements.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The XML text.</returns>
    public static string Xml(JsonObject document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var root = new XElement("SelfBillingDocument");
        Append(root, document);
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root;
    }

    /// <summary>A text of the document in a language.</summary>
    /// <param name="key">The key under "supplier_portal.sb_document".</param>
    /// <param name="language">The two letter language.</param>
    /// <param name="regime">The procedure.</param>
    /// <param name="fallback">The English text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public async Task<string> TextAsync(string key, string language, string regime, string fallback, CancellationToken cancellationToken)
    {
        var italy = string.Equals(regime, SelfBillingVocabulary.Italy, StringComparison.Ordinal);
        var locale = language switch
        {
            "de" => LocaleCode.GermanSwitzerland,
            "fr" => LocaleCode.FrenchSwitzerland,
            "en" => LocaleCode.English,
            _ => italy ? LocaleCode.ItalianItaly : LocaleCode.ItalianSwitzerland,
        };
        return await translator.TranslateAsync("supplier_portal.sb_document." + key, locale, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;
    }

    /// <summary>The statement of the procedure.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="company">The issuer.</param>
    /// <param name="language">The language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sentence.</returns>
    public Task<string> StatementAsync(SelfBillingAgreement agreement, SelfBillingParty supplier, SelfBillingParty company, string language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(company);
        return StatementCoreAsync(agreement, supplier, company, language, cancellationToken);
    }

    /// <summary>Prints the document.</summary>
    /// <param name="run">The run.</param>
    /// <param name="agreement">The agreement.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="company">The issuer.</param>
    /// <param name="document">The structured representation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> PdfAsync(SelfBillingRun run, SelfBillingAgreement agreement, IReadOnlyList<SelfBillingRunLine> lines, SelfBillingParty supplier, SelfBillingParty company, JsonObject document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(document);
        return PdfCoreAsync(run, agreement, lines, supplier, company, document, cancellationToken);
    }

    private static (string? Type, string? Reference) SwissReference(SelfBillingRun run, SelfBillingAgreement agreement, SelfBillingParty supplier)
    {
        if (supplier.QrIban is null && supplier.Iban is null)
        {
            return (null, null);
        }

        // Derived from the agreement and the number, so that a regenerated document carries the same reference.
        var hash = BinaryPrimitives.ReadUInt32BigEndian(SHA256.HashData(Encoding.ASCII.GetBytes(agreement.Id.ToString("N"))));
        var seed = string.Create(CultureInfo.InvariantCulture, $"{run.SequenceYear:0000}{hash:0000000000}{run.SequenceNumber:000000}");
        return supplier.QrIban is not null
            ? ("QRR", SwissPaymentReference.CreateQrReference(seed))
            : ("SCOR", SwissPaymentReference.CreateCreditorReference(seed));
    }

    private static JsonObject Party(SelfBillingParty source) => new()
    {
        ["name"] = source.Name,
        ["vat_number"] = source.VatNumber,
        ["fiscal_code"] = source.FiscalCode,
        ["uid"] = source.Uid,
        ["street"] = source.Street,
        ["postal_code"] = source.PostalCode,
        ["city"] = source.City,
        ["province"] = source.Province,
        ["country"] = source.Country,
        ["iban"] = source.Iban,
        ["qr_iban"] = source.QrIban,
        ["email"] = source.Email,
    };

    private static void Append(XElement parent, JsonObject values)
    {
        foreach (var (key, value) in values)
        {
            var element = new XElement(string.Concat(key.Split('_').Select(w => char.ToUpperInvariant(w[0]) + w[1..])));
            parent.Add(element);
            if (value is JsonArray array)
            {
                var row = string.Equals(key, "lines", StringComparison.Ordinal) ? "Line" : "VatRate";
                foreach (var item in array.OfType<JsonObject>())
                {
                    var child = new XElement(row);
                    element.Add(child);
                    Append(child, item);
                }
            }
            else if (value is JsonObject nested)
            {
                Append(element, nested);
            }
            else if (value is not null)
            {
                element.Value = value.ToString();
            }
        }
    }

    private static JsonNode LineNode(SelfBillingRunLine l) => new JsonObject
    {
        ["line_number"] = l.LineNumber,
        ["reference"] = l.SourceReference,
        ["description"] = l.Description,
        ["performance_date"] = Iso(l.PerformanceDate),
        ["quantity"] = SelfBillingMath.Text4(l.Quantity),
        ["uom"] = l.Uom,
        ["unit_price"] = SelfBillingMath.Text4(l.UnitPrice),
        ["net_amount"] = SelfBillingMath.Text2(l.NetAmount),
        ["vat_rate"] = SelfBillingMath.Text2(l.VatRate),
        ["vat_nature"] = l.VatNature,
    };

    private static JsonNode VatNode(SelfBillingVatDto v) => new JsonObject
    {
        ["rate"] = v.Rate,
        ["nature"] = v.Nature,
        ["legal_reference"] = v.LegalReference,
        ["taxable"] = v.Taxable,
        ["tax"] = v.Tax,
    };

    private static string Describe(SelfBillingParty p) =>
        string.Join(", ", new[] { p.Name, p.Street, $"{p.PostalCode} {p.City}".Trim(), p.Country, p.Uid ?? p.VatNumber }.Where(v => !string.IsNullOrWhiteSpace(v)));

    private static IReadOnlyList<string> Row(SelfBillingRunLine l, bool swiss, string language) =>
    [
        $"{l.Description} ({l.SourceReference})",
        Date(l.PerformanceDate, swiss),
        $"{l.Quantity.ToString("0.####", CultureInfo.InvariantCulture)} {l.Uom}".Trim(),
        Money(l.UnitPrice, swiss, language),
        SelfBillingMath.Text2(l.VatRate) + " %",
        Money(l.NetAmount, swiss, language),
    ];

    private static string? Iso(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Date(DateOnly? day, bool swiss) => day?.ToString(swiss ? "dd.MM.yyyy" : "dd/MM/yyyy", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Money(decimal value, bool swiss, string language)
    {
        var grouped = SelfBillingMath.Amount(value).ToString("#,##0.00", CultureInfo.InvariantCulture);
        var continental = string.Concat(grouped.Select(c => c switch { ',' => '.', '.' => ',', _ => c }));
        return (swiss, language) switch
        {
            (true, _) => grouped.Replace(',', '\''),
            (false, "en") => grouped,
            _ => continental,
        };
    }

    private async Task<string> StatementCoreAsync(SelfBillingAgreement agreement, SelfBillingParty supplier, SelfBillingParty company, string language, CancellationToken cancellationToken)
    {
        var swiss = string.Equals(agreement.FiscalRegime, SelfBillingVocabulary.Switzerland, StringComparison.Ordinal);
        var signed = agreement.AcceptanceSignedOn ?? (agreement.AcceptedAt is { } at ? DateOnly.FromDateTime(at) : agreement.EffectiveFrom);
        var key = swiss ? "ch_statement" : "it_statement";
        var fallback = swiss
            ? "Credit note under the self-billing procedure (Art. {article} of the VAT Act), issued by {issuer} for {supplier} under agreement {agreement} of {date}."
            : "Invoice issued by the buyer on behalf of the supplier (art. 21 DPR 633/72). Agreement no. {agreement} of {date}.";
        var template = await TextAsync(key, language, agreement.FiscalRegime, fallback, cancellationToken).ConfigureAwait(false);
        return template
            .Replace("{article}", SwissLegalArticle, StringComparison.Ordinal)
            .Replace("{issuer}", company.Name, StringComparison.Ordinal)
            .Replace("{supplier}", supplier.Name, StringComparison.Ordinal)
            .Replace("{agreement}", agreement.AgreementNumber, StringComparison.Ordinal)
            .Replace("{date}", Date(signed, swiss), StringComparison.Ordinal);
    }

    private async Task<byte[]> PdfCoreAsync(SelfBillingRun run, SelfBillingAgreement agreement, IReadOnlyList<SelfBillingRunLine> lines, SelfBillingParty supplier, SelfBillingParty company, JsonObject document, CancellationToken cancellationToken)
    {
        var swiss = string.Equals(run.FiscalRegime, SelfBillingVocabulary.Switzerland, StringComparison.Ordinal);
        var language = run.DocumentLanguage ?? "en";
        Task<string> T(string key, string fallback) => TextAsync(key, language, run.FiscalRegime, fallback, cancellationToken);

        var heading = swiss ? "Credit note - self-billing procedure" : "Invoice issued on behalf of the supplier";
        var title = await T(swiss ? "ch_title" : "it_title", heading).ConfigureAwait(false);
        var subtitle = $"{await T("number", "Document no.").ConfigureAwait(false)} {run.DocumentNumber} - {await T("date", "Date").ConfigureAwait(false)} {Date(run.DocumentDate, swiss)}";
        string[] headers =
        [
            await T("description", "Description").ConfigureAwait(false),
            await T("performance_date", "Date of performance").ConfigureAwait(false),
            await T("quantity", "Quantity").ConfigureAwait(false),
            await T("unit_price", "Unit price").ConfigureAwait(false),
            await T("vat_rate", "VAT rate").ConfigureAwait(false),
            await T("net_amount", "Net amount").ConfigureAwait(false),
        ];
        var rows = lines.Select(l => Row(l, swiss, language)).ToList();

        List<string> footer = [];
        foreach (var rate in SelfBillingMath.Totals(lines.Select(l => (l.VatRate, l.VatNature, l.NetAmount)), agreement.VatLegalReference).Breakdown)
        {
            footer.Add($"{await T("vat_amount", "VAT").ConfigureAwait(false)} {rate.Rate} % {rate.Nature}: {await T("taxable_amount", "Taxable amount").ConfigureAwait(false)} {Money(decimal.Parse(rate.Taxable, CultureInfo.InvariantCulture), swiss, language)}, {Money(decimal.Parse(rate.Tax, CultureInfo.InvariantCulture), swiss, language)} {rate.LegalReference}");
        }

        footer.Add($"{await T("total_net", "Total net").ConfigureAwait(false)}: {run.Currency} {Money(run.TotalNet, swiss, language)}");
        footer.Add($"{await T("total_vat", "Total VAT").ConfigureAwait(false)}: {run.Currency} {Money(run.TotalTax, swiss, language)}");
        footer.Add($"{await T("total_gross", "Total to pay").ConfigureAwait(false)}: {run.Currency} {Money(run.TotalGross, swiss, language)}");
        footer.Add($"{await T("payment_due", "Payment due").ConfigureAwait(false)}: {Date(run.PaymentDueDate, swiss)}");
        footer.Add($"IBAN: {supplier.Iban}");
        if (document["payment"]?["reference"]?.ToString() is { } reference)
        {
            if (document["payment"]?["qr_iban"]?.ToString() is { } qrIban)
            {
                footer.Add($"QR-IBAN: {qrIban}");
            }

            footer.Add($"{await T("payment_reference", "Payment reference").ConfigureAwait(false)}: {reference}");
        }

        footer.Add(string.Empty);
        footer.Add($"{await T("supplier", "Supplier (service provider)").ConfigureAwait(false)}: {Describe(supplier)}");
        footer.Add($"{await T("issuer", "Issued by (recipient of the service)").ConfigureAwait(false)}: {Describe(company)}");
        footer.Add(document["legal"]!["statement"]!.ToString());
        if (swiss)
        {
            footer.Add(await T("ch_liability", "The VAT is shown as on an invoice of the supplier; the tax liability of the supplier is not affected.").ConfigureAwait(false));
            footer.Add(await T("ch_objection", "The supplier must object without delay if it does not agree with the content of this credit note; otherwise the credit note is considered accepted.").ConfigureAwait(false));
        }
        else
        {
            footer.Add(await T("it_courtesy", "Courtesy copy: the tax document is the FatturaPA XML file transmitted through SDI.").ConfigureAwait(false));
        }

        return await pdf.RenderAsync(new TabularPdfDocument(title, subtitle, headers, rows, footer), 1, cancellationToken).ConfigureAwait(false);
    }
}
