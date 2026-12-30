// <copyright file="DeleteFiscalDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="DeleteFiscalDeviceCommand"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="emissions">The documents.</param>
/// <param name="day">The open day.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteFiscalDeviceCommandHandler(IRepository<FiscalPrinterDevice> devices, IRepository<FiscalReceiptEmission> emissions, FiscalOpenDay day, IUnitOfWork unitOfWork) : IRequestHandler<DeleteFiscalDeviceCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteFiscalDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteFiscalDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), request.Id);
        var open = await day.EmissionsAsync(device.Id, cancellationToken).ConfigureAwait(false);
        if (open.Count > 0 || await emissions.AnyAsync(e => e.FiscalDeviceId == device.Id && e.TransmissionStatus == FiscalTransmissionStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("device", "device_has_open_day", "The device has receipts of the open day: run the Z closure before deleting it.");
        }

        devices.Remove(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
