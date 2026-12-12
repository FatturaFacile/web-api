// <copyright file="UpdateScanSyncSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScanSync;

/// <summary>
/// Sets the company-wide conflict policy of the offline sync ("PUT /api/v1/wms/sync/settings").
/// </summary>
public sealed record UpdateScanSyncSettingsCommand : ICommand<ScanSyncSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the conflict policy.</summary>
    public Optional<string?> ConflictPolicy { get; init; }
}
