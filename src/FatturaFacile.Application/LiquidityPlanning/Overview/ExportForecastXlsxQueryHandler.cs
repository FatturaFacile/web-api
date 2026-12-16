// <copyright file="ExportForecastXlsxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Handles <see cref="ExportForecastXlsxQuery"/>.</summary>
/// <param name="resolver">The scenario resolver.</param>
/// <param name="reports">The report builder.</param>
/// <param name="textsLoader">The texts of the workbook.</param>
public sealed class ExportForecastXlsxQueryHandler(OverviewResolver resolver, ReportService reports, LiquidityTextsLoader textsLoader) : IRequestHandler<ExportForecastXlsxQuery, LiquidityFileDto>
{
    /// <summary>The media type of an Excel workbook.</summary>
    public const string WorkbookContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <inheritdoc/>
    public Task<LiquidityFileDto> Handle(ExportForecastXlsxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LiquidityFileDto> HandleCoreAsync(ExportForecastXlsxQuery request, CancellationToken cancellationToken)
    {
        var (levers, info) = await resolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        var report = await reports.BuildAsync(levers, request.AsOf.Value, info, cancellationToken).ConfigureAwait(false);
        var texts = await textsLoader.LoadAsync(LiquidityTextsLoader.Resolve(request.Locale.Value), cancellationToken).ConfigureAwait(false);
        return new LiquidityFileDto("liquidity-forecast-" + report.AsOf + ".xlsx", WorkbookContentType, ForecastWorkbookWriter.Write(report, texts));
    }
}
