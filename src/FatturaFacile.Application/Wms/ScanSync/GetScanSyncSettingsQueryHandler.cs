// <copyright file="GetScanSyncSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScanSync;

/// <summary>
/// Handles <see cref="GetScanSyncSettingsQuery"/>: until the settings are saved the policy is "manual".
/// </summary>
/// <param name="settings">The settings.</param>
public sealed class GetScanSyncSettingsQueryHandler(IRepository<ScanSyncSetting> settings)
    : IRequestHandler<GetScanSyncSettingsQuery, ScanSyncSettingDto>
{
    /// <inheritdoc />
    public Task<ScanSyncSettingDto> Handle(GetScanSyncSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ScanSyncSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stored = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new ScanSyncSettingDto(stored?.ConflictPolicy ?? WmsScanConflictPolicies.Manual, WmsScanConflictPolicies.All, stored?.UpdatedAt);
    }
}
