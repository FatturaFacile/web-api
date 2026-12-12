// <copyright file="UpdateScannerDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="UpdateScannerDeviceCommand"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateScannerDeviceCommandHandler(IRepository<ScannerDevice> devices, ScannerDeviceReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateScannerDeviceCommand, ScannerDeviceDto>
{
    /// <inheritdoc />
    public Task<ScannerDeviceDto> Handle(UpdateScannerDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerDeviceDto> HandleCoreAsync(UpdateScannerDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.ScannerDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerDeviceNotFound();
        device.Change(new ScannerDeviceTerms
        {
            Name = command.Name.Value ?? device.Name,
            VendorDriver = command.VendorDriver.Value ?? device.VendorDriver,
            Model = command.Model.HasValue ? command.Model.Value : device.Model,
            OsVersion = command.OsVersion.HasValue ? command.OsVersion.Value : device.OsVersion,
            AppVersion = command.AppVersion.HasValue ? command.AppVersion.Value : device.AppVersion,
            WarehouseId = command.WarehouseId.HasValue ? command.WarehouseId.Value : device.WarehouseId,
            WarehouseZoneId = command.WarehouseZoneId.HasValue ? command.WarehouseZoneId.Value : device.WarehouseZoneId,
            ProfileId = command.ProfileId.HasValue ? command.ProfileId.Value : device.ProfileId,
            AssignedUserId = command.AssignedUserId.HasValue ? command.AssignedUserId.Value : device.AssignedUserId,
            Status = command.Status.Value ?? device.Status,
        });
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }
}
