// <copyright file="DeleteScannerDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="DeleteScannerDeviceCommand"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteScannerDeviceCommandHandler(IRepository<ScannerDevice> devices, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteScannerDeviceCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteScannerDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteScannerDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.ScannerDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerDeviceNotFound();
        devices.Remove(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
