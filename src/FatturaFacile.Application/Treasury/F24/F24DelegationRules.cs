// <copyright file="F24DelegationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// The fiscal rules of a delegation (Laravel "F24DelegationValidator"): taxpayer identity, the data of each section, one side per line and
/// the balance of the credits against the debits. A delegation whose credits cancel the debits exactly is still filed.
/// </summary>
public static partial class F24DelegationRules
{
    [GeneratedRegex(@"^(19|20)\d{2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex YearPattern { get; }

    [GeneratedRegex(@"^\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TwoDigits { get; }

    [GeneratedRegex(@"^\d{4}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FourDigits { get; }

    [GeneratedRegex(@"^\d{5}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FiveDigits { get; }

    [GeneratedRegex(@"^(0[1-9]|1[0-2])(19|20)\d{2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MonthYear { get; }

    [GeneratedRegex("^[A-Za-z]\\d{3}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Cadastral { get; }

    /// <summary>Checks a delegation.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="lines">Its lines, in order.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The problems, empty when valid.</returns>
    public static IReadOnlyList<F24Issue> Check(F24Delegation delegation, IReadOnlyList<F24DelegationLine> lines, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(lines);
        var issues = new List<F24Issue>();
        if (!ItalianTaxCodes.IsValidTaxCode(delegation.TaxpayerFiscalCode))
        {
            issues.Add(Issue("taxpayer_fiscal_code", "taxpayer_fiscal_code_invalid"));
        }

        if (string.IsNullOrWhiteSpace(delegation.TaxpayerName))
        {
            issues.Add(Issue("taxpayer_name", "taxpayer_name_required"));
        }

        if (delegation.PaymentDate < today)
        {
            issues.Add(Issue("payment_date", "payment_date_past"));
        }

        if (lines.Count == 0)
        {
            issues.Add(Issue("lines", "no_lines"));
            return issues;
        }

        var debit = 0m;
        var credit = 0m;
        for (var index = 0; index < lines.Count; index++)
        {
            if (CheckLine(lines[index], "lines." + index.ToString(CultureInfo.InvariantCulture), issues))
            {
                debit += lines[index].DebitAmount;
                credit += lines[index].CreditAmount;
            }
        }

        if (debit == 0m)
        {
            issues.Add(Issue("lines", "no_debit"));
        }
        else if (credit > debit)
        {
            issues.Add(Issue("lines", "credit_exceeds_debit", ("debit", Amount(debit)), ("credit", Amount(credit))));
        }

        return issues;
    }

    /// <summary>Writes the totals of the lines on the delegation.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="lines">The lines.</param>
    public static void ApplyTotals(F24Delegation delegation, IReadOnlyList<F24DelegationLine> lines)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(lines);
        delegation.TotalDebit = lines.Sum(l => l.DebitAmount);
        delegation.TotalCredit = lines.Sum(l => l.CreditAmount);
        delegation.TotalPayable = delegation.TotalDebit - delegation.TotalCredit;
    }

    /// <summary>Formats an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Builds a problem.</summary>
    /// <param name="path">The field.</param>
    /// <param name="code">The code.</param>
    /// <param name="parameters">The values of the message.</param>
    /// <returns>The problem.</returns>
    public static F24Issue Issue(string path, string code, params (string Name, string Value)[] parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return new F24Issue(path, code, parameters.ToDictionary(p => p.Name, p => (object?)p.Value, StringComparer.Ordinal));
    }

    private static bool CheckLine(F24DelegationLine line, string path, List<F24Issue> issues)
    {
        if (!F24Sections.All.Contains(line.Section, StringComparer.Ordinal))
        {
            issues.Add(Issue(path + ".section", "section_invalid"));
            return false;
        }

        if (line.DebitAmount < 0m || line.CreditAmount < 0m)
        {
            issues.Add(Issue(path + ".debit_amount", "amount_invalid"));
            return false;
        }

        if ((line.DebitAmount > 0m) == (line.CreditAmount > 0m))
        {
            issues.Add(Issue(path + ".debit_amount", "one_side_only"));
            return false;
        }

        var known = F24TaxCodeCatalog.Find(line.Section, line.TaxCode);
        if (known is null && line.Section is not (F24Sections.Inps or F24Sections.Inail))
        {
            issues.Add(Issue(path + ".tax_code", "tax_code_unknown", ("code", line.TaxCode)));
        }

        foreach (var (field, code) in SectionProblems(line, known?.RequiresInstallment ?? false))
        {
            issues.Add(Issue(path + "." + field, code));
        }

        return true;
    }

    private static IEnumerable<(string Field, string Code)> SectionProblems(F24DelegationLine line, bool requiresInstallment)
    {
        var institution = line.InstitutionCode ?? string.Empty;
        var yearMissing = !YearPattern.IsMatch(line.ReferenceYear ?? string.Empty);
        var numberMissing = string.IsNullOrEmpty(line.ReferenceNumber);
        return line.Section switch
        {
            F24Sections.Erario => Problems(
                (yearMissing, "reference_year", "reference_year_required"),
                (requiresInstallment && !FourDigits.IsMatch(line.Installment ?? string.Empty), "installment", "installment_required")),
            F24Sections.Inps => Problems(
                (!FourDigits.IsMatch(institution), "institution_code", "institution_code_invalid"),
                (numberMissing, "reference_number", "reference_number_required"),
                (!MonthYear.IsMatch(line.ReferencePeriod ?? string.Empty), "reference_period", "reference_period_invalid")),
            F24Sections.Regioni => Problems(
                (!TwoDigits.IsMatch(institution), "institution_code", "institution_code_invalid"),
                (yearMissing, "reference_year", "reference_year_required")),
            F24Sections.Imu => Problems(
                (!Cadastral.IsMatch(institution), "institution_code", "cadastral_code_invalid"),
                (yearMissing, "reference_year", "reference_year_required")),
            _ => Problems(
                (!FiveDigits.IsMatch(institution), "institution_code", "institution_code_invalid"),
                (numberMissing, "reference_number", "reference_number_required")),
        };
    }

    private static IEnumerable<(string Field, string Code)> Problems(params (bool Failed, string Field, string Code)[] checks) =>
        checks.Where(c => c.Failed).Select(c => (c.Field, c.Code));
}
