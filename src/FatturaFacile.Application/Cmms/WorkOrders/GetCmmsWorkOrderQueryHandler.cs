// <copyright file="GetCmmsWorkOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="GetCmmsWorkOrderQuery"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="book">The work order reader.</param>
public sealed class GetCmmsWorkOrderQueryHandler(CmmsWorkOrderDesk desk, CmmsWorkOrderBook book)
    : IRequestHandler<GetCmmsWorkOrderQuery, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(GetCmmsWorkOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(GetCmmsWorkOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
