// <copyright file="UpdateScanSyncSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScanSync;

/// <summary>
/// Handles <see cref="UpdateScanSyncSettingsCommand"/>: the settings row of the company is created on the first save.
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateScanSyncSettingsCommandHandler(IRepository<ScanSyncSetting> settings, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateScanSyncSettingsCommand, ScanSyncSettingDto>
{
    /// <inheritdoc />
    public Task<ScanSyncSettingDto> Handle(UpdateScanSyncSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScanSyncSettingDto> HandleCoreAsync(UpdateScanSyncSettingsCommand command, CancellationToken cancellationToken)
    {
        var policy = command.ConflictPolicy.Value!;
        var setting = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (setting is null)
        {
            setting = new ScanSyncSetting(policy);
            setting.AssignTenant(tenants.TenantId);
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            setting.Change(policy);
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScanSyncSettingDto(setting.ConflictPolicy, WmsScanConflictPolicies.All, setting.UpdatedAt);
    }
}
