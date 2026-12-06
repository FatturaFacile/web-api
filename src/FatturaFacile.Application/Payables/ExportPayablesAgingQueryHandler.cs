// <copyright file="ExportPayablesAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Builds the payables aging with its detail lines and renders it.
/// </summary>
/// <param name="reader">The aging reader.</param>
/// <param name="exporter">The document renderer.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="currentUser">The current user, whose language labels the file when none is asked.</param>
public sealed class ExportPayablesAgingQueryHandler(
    PayablesAgingReader reader,
    IPayablesAgingExporter exporter,
    ITenantCalendar calendar,
    ICurrentUserService currentUser)
    : IRequestHandler<ExportPayablesAgingQuery, PayablesFile>
{
    private const string FallbackLocale = "en";

    private static readonly string[] Supported = ["it", "de", "fr", "en"];

    /// <inheritdoc />
    public Task<PayablesFile> Handle(ExportPayablesAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Language(string? asked, string? userLocale)
    {
        var candidate = PayableInputs.Text(asked) ?? PayableInputs.Text(userLocale)?.Split(['-', '_'])[0].ToLowerInvariant();
        return candidate is not null && Supported.Contains(candidate, StringComparer.Ordinal) ? candidate : FallbackLocale;
    }

    private async Task<PayablesFile> HandleCoreAsync(ExportPayablesAgingQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var asOf = PayableInputs.Day(filter.AsOf) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var report = await reader.ReportAsync(asOf, PayableInputs.Id(filter.SupplierId), PayableInputs.Text(filter.Currency), withDetail: true, cancellationToken).ConfigureAwait(false);
        var locale = Language(filter.Locale, currentUser.Locale);
        return await (request.Spreadsheet
            ? exporter.XlsxAsync(report, locale, cancellationToken)
            : exporter.PdfAsync(report, locale, cancellationToken)).ConfigureAwait(false);
    }
}
