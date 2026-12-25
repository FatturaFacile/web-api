// <copyright file="CustomsCertificateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>The rules of the origin certificates (Laravel "OriginCertificateService").</summary>
public static class CustomsCertificateRules
{
    /// <summary>The months a movement certificate is valid for.</summary>
    public const int ValidityMonths = 4;

    private const string Turkey = "TR";

    /// <summary>Tells whether the agreement, or the customs union with Turkey, provides a certificate type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="evaluation">The evaluation.</param>
    /// <returns><see langword="true"/> when the type can be issued.</returns>
    public static bool Allows(string type, CustomsOriginEvaluation evaluation)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(evaluation);
        return (string.Equals(type, CustomsOriginCertificateTypes.Atr, StringComparison.Ordinal) && string.Equals(evaluation.ImporterCountry, Turkey, StringComparison.Ordinal))
            || evaluation.Agreement?.ProofTypes.Contains(CustomsOriginCertificateTypes.ProofCode(type), StringComparer.Ordinal) == true;
    }

    /// <summary>
    /// Turns the preferential invoice lines into goods lines. The tariff code comes from the caller, then from the invoice
    /// line; the criterion is P when the goods originate in the exporter country and W otherwise, unless the caller states it.
    /// </summary>
    /// <param name="items">The invoice lines, by position.</param>
    /// <param name="exporterCountry">The country of the company.</param>
    /// <param name="overrides">What the caller states, by invoice line.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<CustomsCertificateLineDto> Propose(
        IEnumerable<InvoiceItem> items,
        string exporterCountry,
        IReadOnlyDictionary<Guid, CustomsCertificateLineInput> overrides)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(overrides);
        return
        [
            .. items
                .Where(i => string.Equals(i.OriginType, InvoiceItem.OriginPreferential, StringComparison.Ordinal))
                .Select(i =>
                {
                    var stated = overrides.GetValueOrDefault(i.Id);
                    var wholly = string.Equals(i.CountryOfOrigin, exporterCountry, StringComparison.OrdinalIgnoreCase);
                    return new CustomsCertificateLineDto
                    {
                        InvoiceItemId = i.Id,
                        Description = i.Description,
                        HsCode = Clean(stated?.HsCode ?? i.TaricCode),
                        OriginCriterion = stated?.OriginCriterion ?? (wholly ? CustomsOriginCriteria.WhollyObtained : CustomsOriginCriteria.Processed),
                        OriginCriterionDetail = stated?.OriginCriterionDetail,
                        CountryOfOrigin = i.CountryOfOrigin,
                        Quantity = i.Quantity,
                        Unit = i.Uom,
                        GrossWeightKg = stated?.GrossWeightKg,
                        Value = i.LineTotal,
                    };
                }),
        ];
    }

    /// <summary>Gets the next number of a series: PREFIX-YEAR-00001.</summary>
    /// <param name="prefix">The prefix with the year and the last dash.</param>
    /// <param name="numbers">The numbers already given with the prefix.</param>
    /// <returns>The number.</returns>
    public static string NextNumber(string prefix, IEnumerable<string> numbers)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentNullException.ThrowIfNull(numbers);
        var last = numbers
            .Select(n => int.TryParse(n.AsSpan(prefix.Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (last + 1L).ToString("D5", System.Globalization.CultureInfo.InvariantCulture);
    }

    private static string? Clean(string? code)
    {
        var text = code is null ? string.Empty : string.Concat(code.Where(c => !char.IsWhiteSpace(c)));
        return text.Length == 0 ? null : text;
    }
}
