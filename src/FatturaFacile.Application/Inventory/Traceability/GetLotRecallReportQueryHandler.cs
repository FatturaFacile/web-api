// <copyright file="GetLotRecallReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="GetLotRecallReportQuery"/> (the legacy "StockLotController@recallReport").
/// </summary>
/// <param name="access">The recall guard.</param>
/// <param name="builder">The dossier builder.</param>
public sealed class GetLotRecallReportQueryHandler(LotRecallAccess access, LotRecallReportBuilder builder)
    : IRequestHandler<GetLotRecallReportQuery, LotRecallReportDto>
{
    /// <inheritdoc/>
    public Task<LotRecallReportDto> Handle(GetLotRecallReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotRecallReportDto> HandleCoreAsync(GetLotRecallReportQuery query, CancellationToken cancellationToken)
    {
        var lot = await access.FindAllowedAsync(query.Id, cancellationToken).ConfigureAwait(false);
        return await builder.BuildAsync(lot, LotRecallOptions.ReportOnly, cancellationToken).ConfigureAwait(false);
    }
}
