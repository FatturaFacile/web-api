// <copyright file="RegisterScannerDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="RegisterScannerDeviceCommand"/>: a device that registers again keeps its record and assignments, and a
/// device without a profile gets the default profile of its driver.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="reader">The presenter.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterScannerDeviceCommandHandler(
    IRepository<ScannerDevice> devices,
    IRepository<ScannerProfile> profiles,
    ScannerDeviceReader reader,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterScannerDeviceCommand, ScannerDeviceDto>
{
    /// <inheritdoc />
    public Task<ScannerDeviceDto> Handle(RegisterScannerDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ScannerDeviceTerms Terms(RegisterScannerDeviceCommand command, ScannerDevice? known, string deviceUid) =>
        new()
        {
            Name = command.Name.Value ?? known?.Name ?? deviceUid,
            VendorDriver = command.VendorDriver.Value!,
            Model = command.Model.Value ?? known?.Model,
            OsVersion = command.OsVersion.Value ?? known?.OsVersion,
            AppVersion = command.AppVersion.Value ?? known?.AppVersion,
            WarehouseId = command.WarehouseId.Value ?? known?.WarehouseId,
            WarehouseZoneId = command.WarehouseZoneId.Value ?? known?.WarehouseZoneId,
            ProfileId = command.ProfileId.Value ?? known?.ProfileId,
            AssignedUserId = command.AssignedUserId.Value ?? known?.AssignedUserId,
            Status = known?.Status ?? WmsScannerStatuses.Active,
        };

    private async Task<ScannerDeviceDto> HandleCoreAsync(RegisterScannerDeviceCommand command, CancellationToken cancellationToken)
    {
        var uid = command.DeviceUid.Value!;
        var now = clock.UtcNow;
        var known = (await devices.ListAsync(d => d.DeviceUid == uid, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var terms = Terms(command, known, uid);
        ScannerDevice device;
        if (known is null)
        {
            device = new ScannerDevice(uid, terms, now);
            device.AssignTenant(tenants.TenantId);
            await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            device = known;
            device.Change(terms);
            devices.Update(device);
        }

        device.Touch(now, command.ClientIp);
        if (device.ProfileId is null && await DefaultProfileAsync(device.VendorDriver, cancellationToken).ConfigureAwait(false) is { } profile)
        {
            device.AssignProfile(profile.Id);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<ScannerProfile?> DefaultProfileAsync(string driver, CancellationToken cancellationToken)
    {
        var candidates = await profiles.ListAsync(p => p.VendorDriver == driver && p.IsActive, cancellationToken).ConfigureAwait(false);
        return candidates.OrderByDescending(p => p.IsDefault).ThenBy(p => p.Code, StringComparer.Ordinal).FirstOrDefault();
    }
}
