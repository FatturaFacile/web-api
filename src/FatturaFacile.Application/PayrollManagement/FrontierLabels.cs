// <copyright file="FrontierLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The labels of the frontier PDF documents and CSV files, from the dictionary of the "payrollFrontier.pdf" group seeded in every
/// locale. A key missing from the dictionary shows its English text.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class FrontierLabels(ITranslator translator)
{
    private const string Group = "payrollFrontier.pdf.";

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["col_item"] = "Item",
        ["col_value"] = "Value",
        ["cert_title"] = "Salary certificate",
        ["cert_employer"] = "Employer",
        ["cert_employee"] = "Employee",
        ["cert_birth_date"] = "Date of birth",
        ["cert_permit"] = "Permit",
        ["cert_period"] = "Period",
        ["cert_gross"] = "Gross salary",
        ["cert_social"] = "AVS/AI/IPG, AD, AINF, LPP contributions",
        ["cert_tax"] = "Withholding tax",
        ["cert_net"] = "Net salary",
        ["cert_box15"] = "Remarks (box 15)",
        ["cert_remark_old"] = "Frontier worker: transitional regime, taxed exclusively in Switzerland.",
        ["cert_remark_new"] = "Frontier worker: new regime, Swiss withholding tax at 80 % and concurrent taxation in Italy.",
        ["cert_remark_telework"] = "Teleworking in Italy: :percent % of the working days.",
        ["cert_remark_municipality"] = "Municipality of residence: :name (ISTAT :istat).",
        ["att_title"] = "Attendance and border return attestation",
        ["att_days_ch"] = "Days worked in Switzerland",
        ["att_remote"] = "Teleworking days in Italy",
        ["att_travel"] = "Business travel days",
        ["att_leave"] = "Leave and holiday days",
        ["att_daily_return"] = "Days with daily return",
        ["att_nights"] = "Nights away from home",
        ["att_compliant"] = "Daily return requirement met",
        ["yes"] = "Yes",
        ["no"] = "No",
        ["comp_istat"] = "ISTAT code",
        ["comp_name"] = "Municipality",
        ["comp_province"] = "Province",
        ["comp_workers"] = "Workers",
        ["comp_days"] = "Days worked in Switzerland",
        ["comp_gross"] = "Gross remuneration (CHF)",
        ["comp_tax"] = "Withholding tax collected (CHF)",
        ["stmt_title"] = "Art. 165 TUIR statement",
        ["stmt_regime"] = "Regime",
        ["stmt_applicable"] = "Art. 165 credit applicable",
        ["stmt_rate"] = "CHF/EUR exchange rate",
        ["stmt_gross_chf"] = "Gross income (CHF)",
        ["stmt_gross_eur"] = "Gross income (EUR)",
        ["stmt_social_eur"] = "Social contributions (EUR)",
        ["stmt_franchigia"] = "Franchigia (EUR)",
        ["stmt_taxable"] = "Taxable base (EUR)",
        ["stmt_swiss_tax"] = "Swiss tax paid (EUR)",
        ["stmt_irpef"] = "IRPEF due (EUR)",
        ["stmt_credit"] = "Foreign tax credit Art. 165 (EUR)",
        ["stmt_residual"] = "Residual IRPEF (EUR)",
        ["stmt_excess"] = "Excess credit (EUR)",
        ["stmt_frozen"] = "Frozen on",
        ["comp_note"] = "Data for the cantonal financial compensation to the border municipalities: the layout belongs to this application and is not an official format.",
    };

    /// <summary>Gets a label in the language of the request.</summary>
    /// <param name="key">The key, without the group.</param>
    /// <param name="parameters">The values of the ":name" placeholders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public Task<string> TextAsync(string key, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        return TextCoreAsync(key, parameters, cancellationToken);
    }

    /// <summary>Gets a label in the language of the request.</summary>
    /// <param name="key">The key, without the group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public Task<string> TextAsync(string key, CancellationToken cancellationToken) => TextAsync(key, parameters: null, cancellationToken);

    /// <summary>Gets the headers of a two column document: the item and its value.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The headers.</returns>
    public async Task<IReadOnlyList<string>> ItemValueHeadersAsync(CancellationToken cancellationToken) =>
        [await TextAsync("col_item", cancellationToken).ConfigureAwait(false), await TextAsync("col_value", cancellationToken).ConfigureAwait(false)];

    private async Task<string> TextCoreAsync(string key, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken)
    {
        var translated = await translator.TranslateAsync(Group + key, locale: null, parameters, cancellationToken).ConfigureAwait(false);
        if (translated is not null)
        {
            return translated;
        }

        var text = English.GetValueOrDefault(key, key);
        if (parameters is not null)
        {
            foreach (var (name, value) in parameters)
            {
                text = text.Replace(":" + name, Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
            }
        }

        return text;
    }
}
