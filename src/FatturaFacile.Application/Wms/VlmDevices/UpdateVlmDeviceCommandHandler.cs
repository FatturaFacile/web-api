// <copyright file="UpdateVlmDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="UpdateVlmDeviceCommand"/>.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="reader">The presenter.</param>
/// <param name="vault">The secrets.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateVlmDeviceCommandHandler(IRepository<VlmDevice> devices, VlmDeviceReader reader, VlmSecretVault vault, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateVlmDeviceCommand, VlmDeviceDto>
{
    /// <inheritdoc />
    public Task<VlmDeviceDto> Handle(UpdateVlmDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmDeviceDto> HandleCoreAsync(UpdateVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.DeviceNotFound();
        device.Change(new VlmDeviceTerms
        {
            Code = command.Code.Value ?? device.Code,
            Name = command.Name.Value ?? device.Name,
            Vendor = command.Vendor.Value ?? device.Vendor,
            WarehouseZoneId = command.WarehouseZoneId.HasValue ? command.WarehouseZoneId.Value : device.WarehouseZoneId,
            EndpointUrl = command.EndpointUrl.HasValue ? command.EndpointUrl.Value : device.EndpointUrl,
            IsActive = command.IsActive.Value ?? device.IsActive,
            SettingsJson = command.Settings.HasValue ? WmsJsonText.FromObject(command.Settings.Value) : device.SettingsJson,
            Notes = command.Notes.HasValue ? command.Notes.Value : device.Notes,
        });
        if (command.AuthToken.HasValue)
        {
            device.ReplaceAuthToken(string.IsNullOrEmpty(command.AuthToken.Value) ? null : vault.Seal(command.AuthToken.Value));
        }

        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }
}
