// <copyright file="F24SummaryPdfContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The printable summary of a delegation: a working paper, not the official form.</summary>
public static class F24SummaryPdfContent
{
    /// <summary>The keys of the labels, under "treasury.f24_pdf.".</summary>
    public static readonly IReadOnlyList<string> Keys =
    [
        "title", "notice", "taxpayer", "fiscal_code", "payment_date", "status", "section", "tax_code", "institution", "reference", "period",
        "debit", "credit", "section_total", "total_debit", "total_credit", "total_payable",
        .. F24DelegationStatuses.All.Select(s => "status_" + s),
        .. F24Sections.All.Select(s => "section_" + s),
    ];

    /// <summary>Builds the document.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="label">The label of a key.</param>
    /// <returns>The document.</returns>
    public static TabularPdfDocument Build(F24Delegation delegation, IReadOnlyList<F24DelegationLine> lines, Func<string, string> label)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(label);
        var rows = new List<IReadOnlyList<string>>();
        foreach (var section in F24Sections.All)
        {
            var inSection = lines.Where(l => string.Equals(l.Section, section, StringComparison.Ordinal)).ToList();
            if (inSection.Count == 0)
            {
                continue;
            }

            var name = label("section_" + section);
            rows.AddRange(inSection.Select(l => Row(name, l)));
            rows.Add([label("section_total") + " " + name, string.Empty, string.Empty, string.Empty, string.Empty, Money(inSection.Sum(l => l.DebitAmount)), Money(inSection.Sum(l => l.CreditAmount))]);
        }

        var subtitle = string.Create(
            CultureInfo.InvariantCulture,
            $"{label("taxpayer")}: {delegation.TaxpayerName} {delegation.TaxpayerFirstName} - {label("fiscal_code")}: {delegation.TaxpayerFiscalCode} - {label("payment_date")}: {delegation.PaymentDate:yyyy-MM-dd} - {label("status")}: {label("status_" + delegation.Status)}");
        return new TabularPdfDocument(
            label("title"),
            subtitle,
            [label("section"), label("tax_code"), label("institution"), label("reference"), label("period"), label("debit"), label("credit")],
            rows,
            [
                $"{label("total_debit")}: {Money(delegation.TotalDebit)}",
                $"{label("total_credit")}: {Money(delegation.TotalCredit)}",
                $"{label("total_payable")}: {Money(delegation.TotalPayable)}",
                label("notice"),
            ]);
    }

    private static string Money(decimal amount) => F24DelegationRules.Amount(amount);

    private static IReadOnlyList<string> Row(string section, F24DelegationLine line) =>
    [
        section, line.TaxCode, line.InstitutionCode ?? string.Empty, line.ReferenceNumber ?? line.Installment ?? string.Empty,
        line.ReferencePeriod ?? line.ReferenceYear ?? string.Empty, Money(line.DebitAmount), Money(line.CreditAmount),
    ];
}
