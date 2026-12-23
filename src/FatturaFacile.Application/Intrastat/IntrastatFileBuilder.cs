// <copyright file="IntrastatFileBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Writes the telematic file of the INTRA lists: a record di testa, then for each list the frontespizio and the rows of sections
/// 1 to 4; ASCII, fixed-position fields, records ending in CR LF. The lists must have passed
/// <see cref="IntrastatDeclarationValidator"/>.
/// </summary>
public static class IntrastatFileBuilder
{
    private const string Terminator = "\r\n";
    private const string DefaultSequence = "01";
    private const string EntratelUserCode = "ZENT";
    private const int EntratelSiteProgressive = 1;
    private const string NegativeLastDigits = "pqrstuvwxy";

    /// <summary>Builds the file.</summary>
    /// <param name="declarations">The declarations, with their lines, in the order they are written.</param>
    /// <param name="request">What the client sent to build the file; it passed the request checks.</param>
    /// <param name="today">The date used when the request has none.</param>
    /// <returns>The file.</returns>
    public static IntrastatFile Build(IReadOnlyList<IntrastatFileDeclaration> declarations, IntrastatFileRequest request, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(declarations);
        ArgumentNullException.ThrowIfNull(request);
        var entratel = string.Equals(request.Channel.Value, IntrastatFileChannels.Entratel, StringComparison.Ordinal);
        var userCode = entratel ? EntratelUserCode : (request.UserCode.Value ?? string.Empty).ToUpperInvariant();
        var date = request.TransmissionDate.Value ?? today;
        var fileName = string.Create(CultureInfo.InvariantCulture, $"{userCode}{date:MMdd}.I{(request.Sequence.Value ?? DefaultSequence).ToUpperInvariant()}");

        var records = new List<string>();
        foreach (var item in declarations)
        {
            AppendDeclaration(records, item);
        }

        var sender = request.SenderCode.Value ?? (declarations.Count == 0 ? null : PresenterOf(declarations[0].Declaration));
        var header = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["user_code"] = userCode,
            ["file_name"] = fileName,
            ["customs_section_code"] = request.CustomsSectionCode.Value,
            ["sender_code"] = sender?.ToUpperInvariant(),
            ["site_progressive"] = Number(entratel ? EntratelSiteProgressive : request.SiteProgressive.Value),
            ["record_count"] = Number(records.Count + 1),
        };
        records.Insert(0, Record(IntrastatRecordLayouts.Header, header));

        var content = Encoding.ASCII.GetBytes(string.Join(Terminator, records) + Terminator);
        return new IntrastatFile(fileName, content, Convert.ToHexStringLower(SHA256.HashData(content)));
    }

    private static string? PresenterOf(IntrastatDeclaration declaration) =>
        string.IsNullOrEmpty(declaration.DelegateVatNumber) ? declaration.ObligatedVatNumber : declaration.DelegateVatNumber;

    private static string? Number(long? value) => value?.ToString(CultureInfo.InvariantCulture);

    private static void AppendDeclaration(List<string> records, IntrastatFileDeclaration item)
    {
        var declaration = item.Declaration;
        var sales = string.Equals(declaration.Flow, IntrastatFlows.Sales, StringComparison.Ordinal);

        Dictionary<string, string?> Fixed(int type, int lineNumber) => new(StringComparer.Ordinal)
        {
            ["fixed_code"] = "EUROX",
            ["presenter_vat_number"] = PresenterOf(declaration),
            ["reference_number"] = Number(declaration.ReferenceNumber),
            ["record_type"] = Number(type),
            ["line_number"] = Number(lineNumber),
        };

        var values = Fixed(0, 0);
        foreach (var section in IntrastatSections.All)
        {
            var rows = item.Lines.Where(l => l.Section == section).ToList();
            var total = rows.Sum(l => section == IntrastatSections.GoodsCorrections && string.Equals(l.Sign, "-", StringComparison.Ordinal) ? -(l.AmountEur ?? 0) : l.AmountEur ?? 0);
            values[string.Create(CultureInfo.InvariantCulture, $"section_{section}_count")] = Number(rows.Count);
            values[string.Create(CultureInfo.InvariantCulture, $"section_{section}_total")] = Number(total);
        }

        values["section_5_count"] = "0";
        values["summary_type"] = sales ? "C" : "A";
        values["year"] = Number(declaration.Year % 100);
        values["periodicity"] = declaration.Periodicity;
        values["period"] = Number(declaration.Period);
        values["obligated_vat_number"] = declaration.ObligatedVatNumber;
        values["content_code"] = Number(declaration.ContentCode);
        values["special_case_code"] = Number(declaration.SpecialCaseCode);
        values["delegate_vat_number"] = declaration.DelegateVatNumber;
        var frontespizio = sales ? IntrastatRecordLayouts.Frontespizio : IntrastatRecordLayouts.Frontespizio.SkipLast(1);
        records.Add(Record([.. IntrastatRecordLayouts.FixedPart, .. frontespizio], values));

        foreach (var line in item.Lines.OrderBy(l => l.Section).ThenBy(l => l.LineNumber))
        {
            var key = string.Create(CultureInfo.InvariantCulture, $"{declaration.Flow}.{line.Section}");
            if (line.Section is IntrastatSections.Goods or IntrastatSections.GoodsCorrections)
            {
                key += "." + declaration.Periodicity;
            }

            var row = Fixed(line.Section, line.LineNumber);
            AddLine(row, line);
            records.Add(Record([.. IntrastatRecordLayouts.FixedPart, .. IntrastatRecordLayouts.Details[key]], row));
        }
    }

    private static void AddLine(Dictionary<string, string?> row, IntrastatDeclarationLine line)
    {
        row["partner_country_code"] = line.PartnerCountryCode;
        row["partner_vat_number"] = line.PartnerVatNumber;
        row["amount_eur"] = Number(line.AmountEur);
        row["amount_currency"] = Number(line.AmountCurrency);
        row["transaction_nature_a"] = line.TransactionNatureA;
        row["transaction_nature_b"] = line.TransactionNatureB;
        row["cn8_code"] = line.Cn8Code;
        row["net_mass_kg"] = Number(line.NetMassKg);
        row["supplementary_units"] = Number(line.SupplementaryUnits);
        row["statistical_value_eur"] = Number(line.StatisticalValueEur);
        row["delivery_terms"] = line.DeliveryTerms;
        row["transport_mode"] = line.TransportMode;
        row["goods_country_code"] = line.GoodsCountryCode;
        row["origin_country_code"] = line.OriginCountryCode;
        row["province_code"] = line.ProvinceCode;
        row["invoice_number"] = line.InvoiceNumber;
        row["invoice_date"] = line.InvoiceDate?.ToString("ddMMyy", CultureInfo.InvariantCulture);
        row["service_code"] = line.ServiceCode;
        row["supply_mode"] = line.SupplyMode;
        row["payment_method"] = line.PaymentMethod;
        row["payment_country_code"] = line.PaymentCountryCode;
        row["corrected_month"] = Number(line.CorrectedMonth);
        row["corrected_quarter"] = Number(line.CorrectedQuarter);
        row["corrected_year"] = Number(line.CorrectedYear % 100);
        row["sign"] = line.Sign;
        row["corrected_customs_section"] = line.CorrectedCustomsSection;
        row["corrected_protocol_year"] = Number(line.CorrectedProtocolYear % 100);
        row["corrected_protocol_number"] = line.CorrectedProtocolNumber;
        row["corrected_line_number"] = Number(line.CorrectedLineNumber);
    }

    private static string Record(IReadOnlyList<IntrastatRecordField> layout, Dictionary<string, string?> values)
    {
        var record = new StringBuilder();
        foreach (var field in layout)
        {
            var text = values.GetValueOrDefault(field.Name) ?? string.Empty;
            _ = record.Append(field.Kind switch
            {
                'X' => Alphanumeric(text, field),
                '9' => Numeric(text, field),
                _ => Signed(text, field),
            });
        }

        return record.ToString();
    }

    private static string Alphanumeric(string text, IntrastatRecordField field) =>
        text.Length <= field.Length && text.All(c => c is >= ' ' and <= '~')
            ? text.PadRight(field.Length, ' ')
            : throw new InvalidOperationException($"Field {field.Name} does not fit its ASCII characters.");

    private static string Numeric(string text, IntrastatRecordField field) =>
        text.Length <= field.Length && text.All(char.IsAsciiDigit)
            ? text.PadLeft(field.Length, '0')
            : throw new InvalidOperationException($"Field {field.Name} is not a number of its length.");

    private static string Signed(string text, IntrastatRecordField field)
    {
        var negative = text is ['-', ..];
        var digits = Numeric(negative ? text[1..] : text, field);
        return negative ? digits[..^1] + NegativeLastDigits[digits[^1] - '0'] : digits;
    }
}
