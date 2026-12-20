// <copyright file="IntrastatLineBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Turns the rows of the invoices into the lines of a declaration: goods go to section 1 and services to section 3, the credit notes to
/// the correction sections 2 and 4 with a negative sign, and the rows that make the same line are added up.
/// </summary>
public static class IntrastatLineBuilder
{
    private const string DefaultNature = "1";
    private const string SkippedUnclassified = "unclassified";
    private const string SkippedZero = "zero_amount";
    private const int InvoiceNumberMax = 15;

    /// <summary>Builds the lines.</summary>
    /// <param name="rows">The rows of the invoices.</param>
    /// <param name="periodicity">The periodicity of the declaration.</param>
    /// <param name="unclassifiedAs">What a row without a CN8 code is declared as; the row is skipped when <see langword="null"/>.</param>
    /// <param name="defaults">The values to use when the documents do not tell.</param>
    /// <returns>The lines, the skipped rows and the warnings.</returns>
    public static IntrastatLineBuild Build(IReadOnlyList<IntrastatSourceLine> rows, string periodicity, string? unclassifiedAs, IntrastatLineDefaults defaults)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(defaults);
        var lines = new Dictionary<string, IntrastatDeclarationLine>(StringComparer.Ordinal);
        var documents = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        var skipped = new List<IntrastatSkippedRow>();
        foreach (var row in rows)
        {
            var kind = row.Cn8 is not null ? IntrastatSupplyKinds.Goods : unclassifiedAs;
            if (row.AmountEur == 0 && row.AmountCurrency == 0)
            {
                skipped.Add(new IntrastatSkippedRow(row.DocumentNumber, row.Description, SkippedZero));
                continue;
            }

            if (kind is null)
            {
                skipped.Add(new IntrastatSkippedRow(row.DocumentNumber, row.Description, SkippedUnclassified));
                continue;
            }

            var line = Create(row, kind, periodicity, defaults);
            var key = KeyOf(line);
            if (lines.TryGetValue(key, out var existing))
            {
                existing.AmountEur = (existing.AmountEur ?? 0) + line.AmountEur;
                existing.AmountCurrency = (existing.AmountCurrency ?? 0) + line.AmountCurrency;
                _ = documents[key].Add(row.DocumentNumber);
            }
            else
            {
                lines[key] = line;
                documents[key] = [with(StringComparer.Ordinal), row.DocumentNumber];
            }
        }

        foreach (var (key, line) in lines)
        {
            line.SourceDocuments = IntrastatJson.Write(documents[key]);
        }

        var numbered = Number([.. lines.Values]);
        return new IntrastatLineBuild(numbered, skipped, WarningsOf(numbered));
    }

    private static List<IntrastatDeclarationLine> Number(List<IntrastatDeclarationLine> lines)
    {
        foreach (var section in lines.GroupBy(l => l.Section))
        {
            var number = 0;
            foreach (var line in section)
            {
                number++;
                line.LineNumber = number;
            }
        }

        return [.. lines.OrderBy(l => l.Section).ThenBy(l => l.LineNumber)];
    }

    private static List<string> WarningsOf(List<IntrastatDeclarationLine> lines)
    {
        var warnings = new List<string>();
        var goods = lines.Where(l => l.Section is IntrastatSections.Goods or IntrastatSections.GoodsCorrections).ToList();
        if (goods.Count > 0)
        {
            warnings.Add("net_mass_missing");
        }

        if (goods.Exists(l => l.Cn8Code is null))
        {
            warnings.Add("goods_without_cn8");
        }

        if (lines.Exists(l => l.Section is IntrastatSections.Services or IntrastatSections.ServicesCorrections && l.ServiceCode is null))
        {
            warnings.Add("services_without_service_code");
        }

        return warnings;
    }

    private static string KeyOf(IntrastatDeclarationLine line) => string.Join(
        '|',
        line.Section,
        line.PartnerCountryCode,
        line.PartnerVatNumber,
        line.Cn8Code,
        line.ServiceCode,
        line.OriginCountryCode,
        line.DeliveryTerms,
        line.InvoiceNumber,
        line.CorrectedYear,
        line.CorrectedMonth,
        line.CorrectedQuarter);

    private static string? Delivery(IntrastatSourceLine row, IntrastatLineDefaults defaults)
    {
        var term = defaults.DeliveryTerms ?? row.DeliveryTerm;
        return term is not null && IntrastatCodes.DeliveryTermGroups.ContainsKey(term) ? term : null;
    }

    private static IntrastatDeclarationLine Create(IntrastatSourceLine row, string kind, string periodicity, IntrastatLineDefaults defaults)
    {
        var goods = string.Equals(kind, IntrastatSupplyKinds.Goods, StringComparison.Ordinal);
        var section = (goods, row.IsCredit) switch
        {
            (true, false) => IntrastatSections.Goods,
            (true, true) => IntrastatSections.GoodsCorrections,
            (false, false) => IntrastatSections.Services,
            (false, true) => IntrastatSections.ServicesCorrections,
        };
        var quarterly = string.Equals(periodicity, IntrastatPeriodicities.Quarterly, StringComparison.Ordinal);
        var line = new IntrastatDeclarationLine
        {
            Section = section,
            PartnerCountryCode = row.PartnerCountry,
            PartnerVatNumber = row.PartnerVat,
            AmountEur = row.AmountEur,
            AmountCurrency = row.AmountCurrency,
            Sign = row.IsCredit ? "-" : null,
        };
        if (row.IsCredit)
        {
            line.CorrectedYear = row.CorrectedDate.Year;
            line.CorrectedMonth = quarterly ? null : row.CorrectedDate.Month;
            line.CorrectedQuarter = quarterly ? ((row.CorrectedDate.Month - 1) / 3) + 1 : null;
        }

        if (goods)
        {
            line.Cn8Code = row.Cn8;
            line.TransactionNatureA = defaults.TransactionNatureA ?? DefaultNature;
            line.TransactionNatureB = defaults.TransactionNatureB ?? DefaultNature;
            line.DeliveryTerms = Delivery(row, defaults);
            line.TransportMode = defaults.TransportMode;
            line.ProvinceCode = defaults.ProvinceCode;
            line.OriginCountryCode = row.OriginCountry;
            line.GoodsCountryCode = row.PartnerCountry;
        }
        else
        {
            line.ServiceCode = defaults.ServiceCode;
            line.SupplyMode = "I";
            line.PaymentCountryCode = defaults.PaymentCountryCode ?? row.PartnerCountry;
            line.InvoiceNumber = row.DocumentNumber.Length > InvoiceNumberMax ? row.DocumentNumber[..InvoiceNumberMax] : row.DocumentNumber;
            line.InvoiceDate = row.DocumentDate;
        }

        return line;
    }
}
