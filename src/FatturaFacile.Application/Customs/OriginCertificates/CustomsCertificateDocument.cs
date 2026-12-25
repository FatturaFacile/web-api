// <copyright file="CustomsCertificateDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Lays a certificate out in the numbered boxes of the movement certificate.</summary>
public static class CustomsCertificateDocument
{
    private const string None = "-";

    /// <summary>Builds the printable document; a cancelled or replaced certificate is clearly marked.</summary>
    /// <param name="certificate">The certificate.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="replacedNumber">The number of the certificate this one replaces.</param>
    /// <param name="pair">The language pair.</param>
    /// <returns>The document.</returns>
    public static TabularPdfDocument Build(CustomsOriginCertificate certificate, IReadOnlyList<CustomsOriginCertificateLine> lines, string? replacedNumber, string pair)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(pair);
        string L(string key) => CustomsCertificateLabels.Both(pair, key);
        var title = L("title_" + certificate.CertificateType);
        if (!string.Equals(certificate.Status, CustomsOriginCertificateStatuses.Issued, StringComparison.Ordinal))
        {
            title = $"*** {L("status_" + certificate.Status)} *** {title}";
        }

        var rows = lines.Select(Row).ToList();
        var footer = new List<string>
        {
            $"{L("gross")}: {lines.Sum(l => l.GrossWeightKg ?? 0m).ToString("0.000", CultureInfo.InvariantCulture)}",
            $"{L("value")} ({certificate.Currency}): {Amount(lines.Sum(l => l.Value))}",
            $"{L("exporter")}: {certificate.ExporterName}, {certificate.ExporterAddress ?? None}, {certificate.ExporterCountry}",
            $"{L("identifier")}: {certificate.ExporterIdentifier ?? None}",
            $"{L("consignee")}: {certificate.ConsigneeName}, {certificate.ConsigneeAddress ?? None}, {certificate.ConsigneeCountry}",
            $"{L("origin_country")}: {certificate.OriginCountry}",
            $"{L("destination_country")}: {certificate.DestinationCountry}",
            $"{L("transport")}: {certificate.TransportDetails ?? None}",
            $"{L("remarks")}: {certificate.Remarks ?? None}",
            $"{L("invoice")}: {certificate.InvoiceNumber ?? None} {Day(certificate.InvoiceDate)}",
            $"{L("authority")}: {certificate.IssuingAuthority}",
            $"{L("place_date")}: {certificate.IssuingPlace} {Day(certificate.IssuedOn)}",
            $"{L("valid_until")}: {Day(certificate.ValidUntil)}",
            L("declaration"),
            L("declaration_text"),
        };
        if (certificate.AgreementCode is not null)
        {
            footer.Add($"{L("agreement")}: {certificate.AgreementCode}");
        }

        if (replacedNumber is not null)
        {
            footer.Add($"{L("replaces")} {replacedNumber}");
        }

        IReadOnlyList<string> headers = ["#", L("goods"), L("hs_code"), L("criterion"), L("quantity"), L("gross"), $"{L("value")} ({certificate.Currency})"];
        return new TabularPdfDocument(title, $"{L("number")}: {certificate.CertificateNumber}", headers, rows, footer);
    }

    private static IReadOnlyList<string> Row(CustomsOriginCertificateLine line) =>
    [
        line.LineNumber.ToString(CultureInfo.InvariantCulture),
        line.Description,
        line.HsCode,
        line.OriginCriterionDetail is null ? line.OriginCriterion : $"{line.OriginCriterion} ({line.OriginCriterionDetail})",
        $"{line.Quantity.ToString("0.####", CultureInfo.InvariantCulture)} {line.Unit}".Trim(),
        line.GrossWeightKg?.ToString("0.000", CultureInfo.InvariantCulture) ?? None,
        Amount(line.Value),
    ];

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Day(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? None;
}
