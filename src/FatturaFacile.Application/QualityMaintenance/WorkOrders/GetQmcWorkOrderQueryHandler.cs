// <copyright file="GetQmcWorkOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="GetQmcWorkOrderQuery"/>.</summary>
/// <param name="desk">The work order desk.</param>
public sealed class GetQmcWorkOrderQueryHandler(QmcWorkOrderDesk desk)
    : IRequestHandler<GetQmcWorkOrderQuery, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(GetQmcWorkOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(GetQmcWorkOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
