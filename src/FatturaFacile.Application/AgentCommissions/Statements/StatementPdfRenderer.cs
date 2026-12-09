// <copyright file="StatementPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Renders a commission statement as a PDF in the language of the recipient (Laravel "StatementRenderer"). The labels come from the
/// backend dictionary ("agent_commissions.statement"), like every other generated document; a label that no locale of the chain
/// holds is written in English. The document is plain text in Helvetica (see <see cref="SimplePdfWriter"/>), so characters outside
/// Latin-1 are written as question marks.
/// </summary>
/// <param name="translator">The translator of the labels.</param>
public sealed class StatementPdfRenderer(ITranslator translator)
{
    /// <summary>The group of the labels in the dictionary.</summary>
    public const string LabelGroup = "agent_commissions.statement";

    private const int CustomerWidth = 24;

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["title"] = "Commission statement",
        ["agent"] = "Agent",
        ["period"] = "Period",
        ["invoice"] = "Invoice",
        ["date"] = "Date",
        ["customer"] = "Customer",
        ["basis"] = "Accrual",
        ["base"] = "Net amount",
        ["rate"] = "Rate %",
        ["commission"] = "Commission",
        ["basis_invoiced"] = "Invoiced",
        ["basis_collected"] = "Collected",
        ["summary"] = "Summary",
        ["own_commission"] = "Direct commissions",
        ["override_commission"] = "Commissions from sub-agents",
        ["clawback"] = "Reversals and credit notes",
        ["gross_commission"] = "Gross commissions",
        ["vat"] = "VAT",
        ["enasarco_base"] = "Enasarco base",
        ["enasarco_agent"] = "Enasarco, agent share",
        ["enasarco_company"] = "Enasarco, company share",
        ["firr"] = "FIRR provision",
        ["withholding_base"] = "Withholding base",
        ["withholding"] = "Withholding tax",
        ["net_payable"] = "Net payable",
        ["blocked"] = "Commissions blocked until the collection is reconciled",
        ["massimale_reached"] = "Yearly Enasarco ceiling reached",
        ["mail_subject"] = "Commission statement :number",
        ["mail_body"] = "Please find attached commission statement :number for the period :from to :to. Net payable: :net :currency.",
    };

    /// <summary>Gets the name of the file a statement is offered under.</summary>
    /// <param name="number">The number of the statement.</param>
    /// <returns>The file name.</returns>
    public static string FileNameOf(string number) => "statement-" + number + ".pdf";

    /// <summary>Formats an amount as the statement prints it: two decimals and an apostrophe between thousands.</summary>
    /// <param name="amount">The amount as text, such as "1234.50".</param>
    /// <returns>The text, such as "1'234.50".</returns>
    public static string Money(string amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        return decimal.TryParse(amount, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value.ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', '\'')
            : amount;
    }

    /// <summary>Translates one label of the statement.</summary>
    /// <param name="key">The key of the label, such as "title" or "mail_subject".</param>
    /// <param name="locale">The locale, or <see langword="null"/> for the language of the request.</param>
    /// <param name="parameters">The values of the placeholders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public Task<string> LabelAsync(string key, LocaleCode? locale, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        return TranslateAsync(key, locale, parameters, cancellationToken);
    }

    /// <summary>Renders a statement.</summary>
    /// <param name="statement">The statement with its lines.</param>
    /// <param name="locale">The language of the labels, or <see langword="null"/> for the language of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public Task<byte[]> RenderAsync(StatementDto statement, LocaleCode? locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return RenderCoreAsync(statement, locale, cancellationToken);
    }

    private static string Fallback(string key, IReadOnlyDictionary<string, object?>? parameters)
    {
        var text = English.GetValueOrDefault(key, key);
        if (parameters is not null)
        {
            foreach (var (name, value) in parameters)
            {
                text = text.Replace(":" + name, Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty, StringComparison.Ordinal);
            }
        }

        return text;
    }

    private static string Clip(string? text) => text is { Length: > CustomerWidth } ? text[..CustomerWidth] : text ?? string.Empty;

    private static IEnumerable<(string Key, string Amount)> Summary(StatementDto statement) =>
    [
        ("own_commission", statement.OwnCommissionTotal),
        ("override_commission", statement.OverrideCommissionTotal),
        ("clawback", statement.ClawbackTotal),
        ("gross_commission", statement.GrossCommission),
        ("vat", statement.VatAmount),
        ("enasarco_base", statement.EnasarcoBase),
        ("enasarco_agent", statement.EnasarcoAgent),
        ("enasarco_company", statement.EnasarcoCompany),
        ("firr", statement.FirrAccrual),
        ("withholding_base", statement.WithholdingBase),
        ("withholding", statement.WithholdingAmount),
        ("net_payable", statement.NetPayable),
        ("blocked", statement.BlockedAmount),
    ];

    private static string Day(DateOnly date) => date.ToString(QueryText.DateFormat, CultureInfo.InvariantCulture);

    private async Task<string> TranslateAsync(string key, LocaleCode? locale, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync($"{LabelGroup}.{key}", locale, parameters, cancellationToken).ConfigureAwait(false);
        return text ?? Fallback(key, parameters);
    }

    private async Task<byte[]> RenderCoreAsync(StatementDto statement, LocaleCode? locale, CancellationToken cancellationToken)
    {
        Task<string> T(string key) => LabelAsync(key, locale, parameters: null, cancellationToken);

        var lines = new List<string>
        {
            $"{await T("agent").ConfigureAwait(false)}: {statement.AgentName}",
            $"{await T("period").ConfigureAwait(false)}: {Day(statement.PeriodStart)} - {Day(statement.PeriodEnd)}",
            string.Empty,
            string.Join(
                " | ",
                await T("invoice").ConfigureAwait(false),
                await T("date").ConfigureAwait(false),
                await T("customer").ConfigureAwait(false),
                await T("basis").ConfigureAwait(false),
                await T("base").ConfigureAwait(false),
                await T("rate").ConfigureAwait(false),
                await T("commission").ConfigureAwait(false)),
        };
        foreach (var line in statement.Lines ?? [])
        {
            lines.Add(string.Join(
                " | ",
                line.InvoiceNumber ?? string.Empty,
                line.InvoiceDate is { } date ? Day(date) : string.Empty,
                Clip(line.CustomerName),
                await T("basis_" + line.AccrualBasis).ConfigureAwait(false),
                Money(line.BaseAmount),
                line.Rate is { } rate ? Money(rate) : string.Empty,
                Money(line.CommissionAmount)));
        }

        lines.Add(string.Empty);
        lines.Add(await T("summary").ConfigureAwait(false));
        foreach (var (key, amount) in Summary(statement))
        {
            lines.Add($"{await T(key).ConfigureAwait(false)}: {Money(amount)} {statement.Currency}");
        }

        if (statement.MassimaleReached)
        {
            lines.Add(await T("massimale_reached").ConfigureAwait(false));
        }

        return SimplePdfWriter.Write($"{await T("title").ConfigureAwait(false)} {statement.Number}", lines);
    }
}
