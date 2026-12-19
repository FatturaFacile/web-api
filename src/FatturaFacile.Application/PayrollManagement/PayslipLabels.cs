// <copyright file="PayslipLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The labels of the payslip PDF, in the language of the request; the English text is the fallback.</summary>
/// <param name="translator">The translator.</param>
public sealed class PayslipLabels(ITranslator translator)
{
    private const string Group = "payrollPayslip.pdf.";

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["title"] = "Payslip",
        ["col_code"] = "Code",
        ["col_description"] = "Description",
        ["col_amount"] = "Amount",
        ["gross"] = "Gross salary",
        ["deductions"] = "Deductions",
        ["net"] = "Net salary",
        ["payout"] = "Payout",
        ["employer"] = "Employer contributions",
        ["currency"] = "Currency",
        ["col_employee"] = "Employee",
        ["labour_book"] = "Labour book",
    };

    /// <summary>Gets a label in the language of the request.</summary>
    /// <param name="key">The key, without the group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public Task<string> TextAsync(string key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        return TextCoreAsync(key, cancellationToken);
    }

    private async Task<string> TextCoreAsync(string key, CancellationToken cancellationToken)
    {
        var translated = await translator.TranslateAsync(Group + key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false);
        return translated ?? English.GetValueOrDefault(key, key);
    }
}
