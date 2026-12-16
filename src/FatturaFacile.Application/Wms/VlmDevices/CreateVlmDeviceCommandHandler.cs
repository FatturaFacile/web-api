// <copyright file="CreateVlmDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="CreateVlmDeviceCommand"/>: the lift starts offline with a new callback secret that is returned once.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="reader">The presenter.</param>
/// <param name="vault">The secrets.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateVlmDeviceCommandHandler(IRepository<VlmDevice> devices, VlmDeviceReader reader, VlmSecretVault vault, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateVlmDeviceCommand, VlmDeviceCreatedDto>
{
    /// <inheritdoc />
    public Task<VlmDeviceCreatedDto> Handle(CreateVlmDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmDeviceCreatedDto> HandleCoreAsync(CreateVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        var secret = VlmSecretVault.NewSecret();
        var device = new VlmDevice(
            command.WarehouseId.Value!.Value,
            new VlmDeviceTerms
            {
                Code = command.Code.Value!,
                Name = command.Name.Value!,
                Vendor = command.Vendor.Value!,
                WarehouseZoneId = command.WarehouseZoneId.Value,
                EndpointUrl = command.EndpointUrl.Value,
                IsActive = command.IsActive.Value ?? true,
                SettingsJson = WmsJsonText.FromObject(command.Settings.Value),
                Notes = command.Notes.Value,
            },
            vault.Seal(secret));
        if (!string.IsNullOrEmpty(command.AuthToken.Value))
        {
            device.ReplaceAuthToken(vault.Seal(command.AuthToken.Value));
        }

        device.AssignTenant(tenants.TenantId);
        await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new VlmDeviceCreatedDto((await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0], secret);
    }
}
