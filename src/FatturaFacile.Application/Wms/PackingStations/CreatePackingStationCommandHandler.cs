// <copyright file="CreatePackingStationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="CreatePackingStationCommand"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="reader">The presenter.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePackingStationCommandHandler(IRepository<PackingStation> stations, PackingStationReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePackingStationCommand, PackingStationDto>
{
    /// <inheritdoc />
    public Task<PackingStationDto> Handle(CreatePackingStationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingStationDto> HandleCoreAsync(CreatePackingStationCommand command, CancellationToken cancellationToken)
    {
        var station = new PackingStation(
            command.WarehouseId.Value!.Value,
            command.Code.Value!,
            command.Name.Value!,
            (command.ScaleMode.Value ?? WmsScaleModes.Manual, command.ScaleEndpoint.Value),
            (command.LabelPrinterName.Value, command.DocPrinterName.Value),
            command.IsActive.Value ?? true);
        station.AssignTenant(tenants.TenantId);
        await stations.AddAsync(station, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([station], cancellationToken).ConfigureAwait(false))[0];
    }
}
