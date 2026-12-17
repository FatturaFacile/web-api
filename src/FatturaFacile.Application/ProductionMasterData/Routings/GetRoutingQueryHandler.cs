// <copyright file="GetRoutingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Reads a routing.</summary>
/// <param name="routings">The routings.</param>
/// <param name="reader">The reader.</param>
public sealed class GetRoutingQueryHandler(IRepository<ManufacturingRouting> routings, RoutingReader reader)
    : IRequestHandler<GetRoutingQuery, RoutingDto>
{
    /// <inheritdoc/>
    public Task<RoutingDto> Handle(GetRoutingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoutingDto> HandleCoreAsync(GetRoutingQuery request, CancellationToken cancellationToken)
    {
        var routing = await routings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.RoutingNotFound();
        return await reader.DescribeAsync(routing, cancellationToken).ConfigureAwait(false);
    }
}
