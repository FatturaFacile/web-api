// <copyright file="ListAdrVehiclesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the vehicles.</summary>
/// <param name="vehicles">The vehicles dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListAdrVehiclesQueryHandler(
    IRepository<AdrVehicleProfile> vehicles,
    IMapper mapper)
    : IRequestHandler<ListAdrVehiclesQuery, IReadOnlyList<AdrVehicleProfileDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<AdrVehicleProfileDto>> Handle(ListAdrVehiclesQuery request, CancellationToken cancellationToken)
    {
        var found = await vehicles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<AdrVehicleProfileDto>>(found.OrderBy(v => v.LicensePlate, StringComparer.OrdinalIgnoreCase).ToList());
    }
}
