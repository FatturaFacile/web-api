// <copyright file="ListCarrierDriversQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Handles <see cref="ListCarrierDriversQuery"/>.
/// </summary>
public sealed class ListCarrierDriversQueryHandler : IRequestHandler<ListCarrierDriversQuery, IReadOnlyList<CarrierDriverDefinition>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CarrierDriverDefinition>> Handle(ListCarrierDriversQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(CarrierDrivers.Definitions);
    }
}
