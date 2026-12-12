// <copyright file="GetCrossDockOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="GetCrossDockOrderQuery"/>.
/// </summary>
/// <param name="orders">The orders.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetCrossDockOrderQueryHandler(IRepository<CrossDockOrder> orders, CrossDockReader reader)
    : IRequestHandler<GetCrossDockOrderQuery, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(GetCrossDockOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(GetCrossDockOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.OrderId, cancellationToken).ConfigureAwait(false) ?? throw CrossDockErrors.NotFound();
        return (await reader.PresentAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
