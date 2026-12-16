// <copyright file="NoticePdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>
/// Renders a dunning notice as a PDF in the language of the notice. The text comes from the notice itself (rendered from its template
/// when it was created) and the captions from the "labels" template of the language (Laravel "NoticeRenderer").
/// </summary>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="templates">The templates.</param>
/// <param name="lines">The notice lines.</param>
/// <param name="contacts">The customers.</param>
/// <param name="company">The company.</param>
public sealed class NoticePdfRenderer(
    ITabularPdfRenderer renderer,
    TemplateResolver templates,
    IRepository<DunningNoticeLine> lines,
    IRepository<Contact> contacts,
    DunningCompany company)
{
    private const string DateFormat = "dd.MM.yyyy";

    /// <summary>Formats an amount the way the notices print it: two decimals, an apostrophe between the thousands.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Swiss(decimal amount) => amount.ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', '\'');

    /// <summary>Renders the notice.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF bytes.</returns>
    public Task<byte[]> RenderAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return RenderCoreAsync(notice, cancellationToken);
    }

    private static IReadOnlyList<string> Row(DunningNoticeLine line) =>
    [
        line.DocumentNumber ?? string.Empty,
        line.DueDate.ToString(DateFormat, CultureInfo.InvariantCulture),
        Swiss(line.Principal),
        line.InterestDays.ToString(CultureInfo.InvariantCulture),
        Swiss(line.Interest),
    ];

    private async Task<byte[]> RenderCoreAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        var labels = await templates.LabelsAsync(notice.Locale, cancellationToken).ConfigureAwait(false);
        var own = (await lines.ListAsync(l => l.NoticeId == notice.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.DueDate).ToList();
        var customer = await contacts.GetByIdAsync(notice.CustomerId, cancellationToken).ConfigureAwait(false);
        var name = await company.NameAsync(cancellationToken).ConfigureAwait(false);
        string T(string key) => labels.GetValueOrDefault(key, string.Empty);
        string Money(decimal amount) => notice.Currency + " " + Swiss(amount);
        var footer = new List<string>();
        footer.AddRange((notice.Body ?? string.Empty).Split('\n').Select(line => line.TrimEnd('\r')));
        footer.Add(string.Empty);
        footer.Add($"{T("total_principal")}: {Money(notice.Principal)}");
        footer.Add($"{T("total_interest")}: {Money(notice.Interest)}");
        footer.Add($"{T("total_fee")}: {Money(notice.Fee)}");
        footer.Add($"{T("total_due")}: {Money(notice.Total)}");
        footer.Add($"{T("pay_by")}: {notice.NewDueDate?.ToString(DateFormat, CultureInfo.InvariantCulture)}");
        var debtor = customer is null ? string.Empty : CustomerNames.Of(customer);
        var subtitle = $"{name} - {T("to")}: {debtor} - {T("notice_number")}: {notice.Number} - {T("date")}: {notice.IssuedOn.ToString(DateFormat, CultureInfo.InvariantCulture)}";
        IReadOnlyList<string> headers = [T("document"), T("due_date"), T("principal"), T("days"), T("interest")];
        IReadOnlyList<IReadOnlyList<string>> rows = [.. own.Select(Row)];
        return await renderer.RenderAsync(new TabularPdfDocument(notice.Subject, subtitle, headers, rows, footer), firstPage: 1, cancellationToken).ConfigureAwait(false);
    }
}
