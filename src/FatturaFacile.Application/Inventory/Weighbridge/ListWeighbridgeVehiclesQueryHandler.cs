// <copyright file="ListWeighbridgeVehiclesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="ListWeighbridgeVehiclesQuery"/> (the legacy "WeighbridgeController::vehicles").
/// </summary>
/// <param name="vehicles">The vehicle cards.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListWeighbridgeVehiclesQueryHandler(IRepository<WeighbridgeVehicle> vehicles, IGridQuery gridQuery)
    : IRequestHandler<ListWeighbridgeVehiclesQuery, GridResult<WeighbridgeVehicleDto>>
{
    private static readonly GridColumnMap<WeighbridgeVehicle> Columns = new GridColumnMap<WeighbridgeVehicle>()
        .Add("id", v => v.Id)
        .Add("license_plate", v => v.LicensePlate)
        .Add("card_number", v => v.CardNumber)
        .Add("contact_id", v => v.ContactId)
        .Add("is_active", v => v.IsActive)
        .Add("created_at", v => v.CreatedAt);

    /// <inheritdoc />
    public Task<GridResult<WeighbridgeVehicleDto>> Handle(ListWeighbridgeVehiclesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WeighbridgeVehicleDto>> HandleCoreAsync(ListWeighbridgeVehiclesQuery request, CancellationToken cancellationToken)
    {
        var ordered = vehicles.Query().OrderBy(v => v.LicensePlate).ThenBy(v => v.Id);
        var page = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(WeighbridgeReader.Vehicle);
    }
}
