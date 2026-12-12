// <copyright file="UpdatePackingStationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="UpdatePackingStationCommand"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePackingStationCommandHandler(IRepository<PackingStation> stations, PackingStationReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePackingStationCommand, PackingStationDto>
{
    /// <inheritdoc />
    public Task<PackingStationDto> Handle(UpdatePackingStationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingStationDto> HandleCoreAsync(UpdatePackingStationCommand command, CancellationToken cancellationToken)
    {
        var station = await stations.GetByIdAsync(command.PackingStationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PackingStationNotFound();
        station.Change(
            command.Code.Value ?? station.Code,
            command.Name.Value ?? station.Name,
            (command.ScaleMode.Value ?? station.ScaleMode, command.ScaleEndpoint.HasValue ? command.ScaleEndpoint.Value : station.ScaleEndpoint),
            (command.LabelPrinterName.HasValue ? command.LabelPrinterName.Value : station.LabelPrinterName, command.DocPrinterName.HasValue ? command.DocPrinterName.Value : station.DocPrinterName),
            command.IsActive.Value ?? station.IsActive);
        stations.Update(station);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([station], cancellationToken).ConfigureAwait(false))[0];
    }
}
