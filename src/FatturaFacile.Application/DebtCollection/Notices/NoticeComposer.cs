// <copyright file="NoticeComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Numbers a notice and renders its text from the template of its code and language.</summary>
/// <param name="templates">The templates.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="company">The company.</param>
public sealed class NoticeComposer(TemplateResolver templates, NoticeNumbering numbering, DunningCompany company)
{
    private const string DateFormat = "dd.MM.yyyy";

    private static readonly Dictionary<string, string> LegalBasis = new(StringComparer.Ordinal)
    {
        [DebtJurisdictions.Switzerland] = "Art. 104 CO",
        [DebtJurisdictions.Italy] = "D.Lgs. 231/2002",
    };

    /// <summary>Formats an amount for a text: two decimals, a point.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string FormatAmount(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>Takes the number and renders the subject and the body of a notice.</summary>
    /// <param name="draft">The notice to create.</param>
    /// <param name="totals">Its amounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number, the subject and the body.</returns>
    public Task<(string Number, string Subject, string Body)> ComposeAsync(NoticeDraft draft, NoticeTotals totals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(totals);
        return ComposeCoreAsync(draft, totals, cancellationToken);
    }

    private async Task<(string Number, string Subject, string Body)> ComposeCoreAsync(NoticeDraft draft, NoticeTotals totals, CancellationToken cancellationToken)
    {
        var number = await numbering.NextAsync(draft.IssuedOn.Year, cancellationToken).ConfigureAwait(false);
        var rate = draft.Lines.Count == 0 ? "0" : draft.Lines[0].RatePercent.ToString("0.####", CultureInfo.InvariantCulture);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["customer_name"] = CustomerNames.Of(draft.Customer),
            ["company_name"] = await company.NameAsync(cancellationToken).ConfigureAwait(false),
            ["notice_number"] = number,
            ["issued_on"] = draft.IssuedOn.ToString(DateFormat, CultureInfo.InvariantCulture),
            ["new_due_date"] = draft.NewDueDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            ["currency"] = draft.Currency,
            ["principal"] = FormatAmount(totals.Principal),
            ["interest"] = FormatAmount(totals.Interest),
            ["fee"] = FormatAmount(draft.Fee),
            ["total"] = FormatAmount(totals.Total),
            ["interest_rate"] = rate,
            ["legal_basis"] = LegalBasis.GetValueOrDefault(draft.Jurisdiction, string.Empty),
            ["items"] = string.Join('\n', draft.Lines.Select(l => $"{l.DocumentNumber} - {l.DueDate.ToString(DateFormat, CultureInfo.InvariantCulture)} - {draft.Currency} {FormatAmount(l.Principal)}")),
        };
        var (subject, body) = await templates.RenderAsync(draft.TemplateCode, draft.Locale, draft.Jurisdiction, values, cancellationToken).ConfigureAwait(false);
        return (number, subject, body);
    }
}
