// <copyright file="PayrollCertificateLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The labels of the salary certificate PDF, in the language of the request; the English text is the fallback.</summary>
/// <param name="translator">The translator.</param>
public sealed class PayrollCertificateLabels(ITranslator translator)
{
    private const string Group = "payrollCertificate.pdf.";

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["title"] = "Salary certificate",
        ["col_box"] = "Box",
        ["col_description"] = "Description",
        ["col_amount"] = "Amount",
        ["employee"] = "Employee",
        ["period"] = "Period",
        ["box_1"] = "Salary",
        ["box_2"] = "Fringe benefits",
        ["box_3"] = "Irregular payments",
        ["box_4"] = "Capital payments",
        ["box_7"] = "Other payments",
        ["box_8"] = "Gross total",
        ["box_9"] = "AHV, IV, EO, ALV and NBU contributions",
        ["box_10"] = "Pension fund contributions",
        ["box_11"] = "Net total",
        ["box_12"] = "Withholding tax",
        ["box_13"] = "Expense reimbursements",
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
