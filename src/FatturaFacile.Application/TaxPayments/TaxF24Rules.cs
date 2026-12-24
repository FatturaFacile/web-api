// <copyright file="TaxF24Rules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// The invariants of a delegation (Laravel "F24DelegationRules"): totals by section, the Entratel channel forced by horizontal offsets and
/// the check of every line against the catalogue and against Art. 37 DL 223/2006.
/// </summary>
public static class TaxF24Rules
{
    /// <summary>The overdue tax roll debt above which offsets are blocked (Art. 31 DL 78/2010).</summary>
    public const decimal OverdueRollsThreshold = 1500m;

    /// <summary>Totals the lines by section, in the order of their first use.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The subtotals.</returns>
    public static IReadOnlyDictionary<string, TaxSectionSubtotal> Subtotals(IReadOnlyList<TaxF24Line> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return lines.GroupBy(l => l.Section, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => new TaxSectionSubtotal(g.Sum(l => l.DebitAmount), g.Sum(l => l.CreditAmount)), StringComparer.Ordinal);
    }

    /// <summary>Gets the channel of a delegation: offsets force Entratel.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="requested">The requested channel.</param>
    /// <returns>The channel.</returns>
    public static string ResolveChannel(IReadOnlyList<TaxF24Line> lines, string requested)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return lines.Sum(l => l.CreditAmount) > 0 ? TaxTransmissionChannels.AdeF24Entratel : requested;
    }

    /// <summary>Runs every check.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="catalog">The catalogue, by code.</param>
    /// <param name="overdueRolls">The overdue tax roll debt.</param>
    /// <returns>The failed checks.</returns>
    public static IReadOnlyList<TaxF24IssueDto> Check(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> lines, IReadOnlyDictionary<string, TaxPaymentCode> catalog, decimal overdueRolls)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(catalog);
        if (lines.Count == 0)
        {
            return [Issue("lines", "F24_NO_LINES")];
        }

        var issues = new List<TaxF24IssueDto>();
        var allowed = TaxF24ModelTypes.AllowedSections(delegation.ModelType);
        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(issues, string.Create(CultureInfo.InvariantCulture, $"lines.{index}"), lines[index], catalog.GetValueOrDefault(lines[index].TaxCode), allowed);
        }

        var credit = lines.Sum(l => l.CreditAmount);
        var net = lines.Sum(l => l.DebitAmount) - credit;
        if (credit > 0 && !TaxF24ModelTypes.AllowsOffsets(delegation.ModelType))
        {
            issues.Add(Issue("lines", "F24_MODEL_NO_OFFSETS", ("model", delegation.ModelType)));
        }

        if (net < 0)
        {
            issues.Add(Issue("lines", "F24_NEGATIVE_BALANCE", ("net", Money(net))));
        }

        if (credit > 0 && !string.Equals(delegation.TransmissionChannel, TaxTransmissionChannels.AdeF24Entratel, StringComparison.Ordinal))
        {
            issues.Add(Issue("transmission_channel", "F24_OFFSET_REQUIRES_ENTRATEL"));
        }

        if (credit > 0 && overdueRolls > OverdueRollsThreshold)
        {
            issues.Add(Issue("lines", "F24_OFFSET_BLOCKED_OVERDUE_ROLLS", ("overdue", Money(overdueRolls))));
        }

        return issues;
    }

    /// <summary>Builds an issue.</summary>
    /// <param name="path">The request path.</param>
    /// <param name="code">The code.</param>
    /// <param name="parameters">The placeholder values.</param>
    /// <returns>The issue.</returns>
    public static TaxF24IssueDto Issue(string path, string code, params (string Name, string Value)[] parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return new TaxF24IssueDto(path, code, parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal));
    }

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static void CheckLine(List<TaxF24IssueDto> issues, string path, TaxF24Line line, TaxPaymentCode? entry, IReadOnlyList<string> allowedSections)
    {
        var code = ("code", line.TaxCode);
        if (entry is null)
        {
            issues.Add(Issue(path + ".tax_code", "F24_UNKNOWN_TAX_CODE", code));
            return;
        }

        if (!allowedSections.Contains(line.Section, StringComparer.Ordinal))
        {
            issues.Add(Issue(path + ".section", "F24_SECTION_NOT_ALLOWED", ("section", line.Section)));
        }

        if (!string.Equals(entry.Section, line.Section, StringComparison.Ordinal))
        {
            issues.Add(Issue(path + ".section", "F24_CODE_WRONG_SECTION", code, ("section", entry.Section)));
        }

        CheckAmounts(issues, path, line, entry);
        (bool Required, string Field, string? Value)[] fields =
        [
            (entry.RequiresRateazione, "installment", line.Installment),
            (entry.RequiresMese, "installment", line.Installment),
            (entry.RequiresAnno, "year", line.ReferenceYear),
            (entry.RequiresCodiceEnte, "entity_code", line.EntityCode),
            (entry.RequiresMatricola, "reference_number", line.ReferenceNumber),
        ];
        issues.AddRange(fields
            .Where(f => f.Required && string.IsNullOrWhiteSpace(f.Value))
            .Select(f => Issue(path + "." + f.Field, "F24_FIELD_REQUIRED", code, ("field", f.Field))));
        if (line.ReferenceYear is { Length: > 0 } year && (year.Length != 4 || !year.All(char.IsAsciiDigit)))
        {
            issues.Add(Issue(path + ".year", "F24_YEAR_FORMAT", code));
        }
    }

    private static void CheckAmounts(List<TaxF24IssueDto> issues, string path, TaxF24Line line, TaxPaymentCode entry)
    {
        var code = ("code", line.TaxCode);
        var debit = line.DebitAmount;
        var credit = line.CreditAmount;
        if (debit <= 0 && credit <= 0)
        {
            issues.Add(Issue(path + ".debit", "F24_LINE_EMPTY", code));
        }

        if (debit > 0 && credit > 0)
        {
            issues.Add(Issue(path + ".credit", "F24_LINE_DEBIT_AND_CREDIT", code));
        }

        if (debit > 0 && !entry.AllowedDebit)
        {
            issues.Add(Issue(path + ".debit", "F24_DEBIT_NOT_ALLOWED", code));
        }

        if (credit > 0 && !entry.AllowedCredit)
        {
            issues.Add(Issue(path + ".credit", "F24_CREDIT_NOT_ALLOWED", code));
        }
    }
}
