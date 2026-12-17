// <copyright file="GetQmcWorkOrderBoardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="GetQmcWorkOrderBoardQuery"/>.</summary>
/// <param name="selection">The selection.</param>
/// <param name="book">The work order book.</param>
public sealed class GetQmcWorkOrderBoardQueryHandler(QmcWorkOrderSelection selection, QmcWorkOrderBook book)
    : IRequestHandler<GetQmcWorkOrderBoardQuery, IReadOnlyDictionary<string, IReadOnlyList<QmcWorkOrderDto>>>
{
    private const int BoardSize = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, IReadOnlyList<QmcWorkOrderDto>>> Handle(GetQmcWorkOrderBoardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, IReadOnlyList<QmcWorkOrderDto>>> HandleCoreAsync(GetQmcWorkOrderBoardQuery request, CancellationToken cancellationToken)
    {
        var query = await selection.QueryAsync(request.Filters, cancellationToken).ConfigureAwait(false);
        var described = await book.DescribeAsync([.. query.Take(BoardSize)], full: false, cancellationToken).ConfigureAwait(false);
        return QmcWorkOrderKinds.Statuses.ToDictionary(
            x => x,
            x => (IReadOnlyList<QmcWorkOrderDto>)[.. described.Where(o => string.Equals(o.Status, x, StringComparison.Ordinal))],
            StringComparer.Ordinal);
    }
}
