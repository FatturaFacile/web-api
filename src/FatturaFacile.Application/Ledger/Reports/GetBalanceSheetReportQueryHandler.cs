// <copyright file="GetBalanceSheetReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Handles <see cref="GetBalanceSheetReportQuery"/>: the statutory book.
/// </summary>
/// <param name="service">The balance sheet service.</param>
public sealed class GetBalanceSheetReportQueryHandler(BalanceSheetReportService service) : IRequestHandler<GetBalanceSheetReportQuery, BalanceSheetReportDto>
{
    /// <inheritdoc/>
    public Task<BalanceSheetReportDto> Handle(GetBalanceSheetReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.BuildAsync(request.AsOf!.Value, request.CompareAsOf, request.PresentationCurrency, ledger: null, cancellationToken);
    }
}
