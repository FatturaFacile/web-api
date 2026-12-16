// <copyright file="ExportReportPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Handles <see cref="ExportReportPdfQuery"/>.</summary>
/// <param name="resolver">The scenario resolver.</param>
/// <param name="reports">The report builder.</param>
/// <param name="textsLoader">The texts of the report.</param>
public sealed class ExportReportPdfQueryHandler(OverviewResolver resolver, ReportService reports, LiquidityTextsLoader textsLoader) : IRequestHandler<ExportReportPdfQuery, LiquidityFileDto>
{
    /// <inheritdoc/>
    public Task<LiquidityFileDto> Handle(ExportReportPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LiquidityFileDto> HandleCoreAsync(ExportReportPdfQuery request, CancellationToken cancellationToken)
    {
        var (levers, info) = await resolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        var report = await reports.BuildAsync(levers, request.AsOf.Value, info, cancellationToken).ConfigureAwait(false);
        var texts = await textsLoader.LoadAsync(LiquidityTextsLoader.Resolve(request.Locale.Value), cancellationToken).ConfigureAwait(false);
        return new LiquidityFileDto("liquidity-report-" + report.AsOf + ".pdf", "application/pdf", ReportPdfWriter.Write(report, texts));
    }
}
