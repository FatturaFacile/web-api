// <copyright file="BillingLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Documents;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The words printed on an invoice or quote, in the language of the document.</summary>
/// <param name="Title">"Invoice" or "Quote".</param>
/// <param name="Date">The heading of the date.</param>
/// <param name="DueDate">The heading of the day to pay by, or until which the quote is valid.</param>
/// <param name="Description">The heading of the descriptions.</param>
/// <param name="Quantity">The heading of the quantities.</param>
/// <param name="Price">The heading of the unit prices.</param>
/// <param name="Vat">The heading of the VAT rates.</param>
/// <param name="Amount">The heading of the amounts.</param>
/// <param name="NetTotal">The total without VAT.</param>
/// <param name="VatOn">The VAT of a rate, with ":rate" and ":taxable".</param>
/// <param name="Total">The total.</param>
/// <param name="Stamp">"Paid on :date" or "Accepted on :date".</param>
/// <param name="Page">"Page :page of :pages".</param>
/// <param name="VatNumber">The heading of the VAT number.</param>
public sealed record BillingLabels(
    string Title,
    string Date,
    string DueDate,
    string Description,
    string Quantity,
    string Price,
    string Vat,
    string Amount,
    string NetTotal,
    string VatOn,
    string Total,
    string Stamp,
    string Page,
    string VatNumber)
{
    private const string Prefix = "TOOLS.DOCUMENT.PDF_";

    /// <summary>Gets the word for the document.</summary>
    /// <param name="texts">The translated labels.</param>
    /// <param name="tool">The tool.</param>
    /// <param name="language">The language of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>"Invoice" or "Quote", ready to print.</returns>
    public static Task<string> TitleAsync(ToolTexts texts, string tool, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return TitleCoreAsync(texts, tool, language, cancellationToken);
    }

    /// <summary>Gets every word of the document.</summary>
    /// <param name="texts">The translated labels.</param>
    /// <param name="tool">The tool.</param>
    /// <param name="language">The language of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The words.</returns>
    public static Task<BillingLabels> LoadAsync(ToolTexts texts, string tool, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return LoadCoreAsync(texts, tool, language, cancellationToken);
    }

    private static async Task<string> TitleCoreAsync(ToolTexts texts, string tool, string? language, CancellationToken cancellationToken)
    {
        var key = Prefix + (BillingTools.IsInvoice(tool) ? "INVOICE" : "QUOTE");
        return ToolPdfText.Clean(await texts.GetAsync(key, ToolDocumentLanguages.LocaleOf(language), cancellationToken).ConfigureAwait(false));
    }

    private static async Task<BillingLabels> LoadCoreAsync(ToolTexts texts, string tool, string? language, CancellationToken cancellationToken)
    {
        var locale = ToolDocumentLanguages.LocaleOf(language);
        var invoice = BillingTools.IsInvoice(tool);
        async Task<string> Label(string key) =>
            ToolPdfText.Clean(await texts.GetAsync(Prefix + key, locale, cancellationToken).ConfigureAwait(false));

        return new BillingLabels(
            await TitleAsync(texts, tool, language, cancellationToken).ConfigureAwait(false),
            await Label("DATE").ConfigureAwait(false),
            await Label(invoice ? "DUE_DATE" : "VALID_UNTIL").ConfigureAwait(false),
            await Label("DESCRIPTION").ConfigureAwait(false),
            await Label("QUANTITY").ConfigureAwait(false),
            await Label("PRICE").ConfigureAwait(false),
            await Label("VAT").ConfigureAwait(false),
            await Label("AMOUNT").ConfigureAwait(false),
            await Label("NET_TOTAL").ConfigureAwait(false),
            await Label("VAT_ON").ConfigureAwait(false),
            await Label("TOTAL").ConfigureAwait(false),
            await Label(invoice ? "PAID_ON" : "ACCEPTED_ON").ConfigureAwait(false),
            await Label("PAGE").ConfigureAwait(false),
            await Label("VAT_NUMBER").ConfigureAwait(false));
    }
}
