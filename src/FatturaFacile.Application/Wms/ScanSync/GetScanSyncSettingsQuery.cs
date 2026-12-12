// <copyright file="GetScanSyncSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScanSync;

/// <summary>
/// Reads the offline sync settings ("GET /api/v1/wms/sync/settings").
/// </summary>
public sealed record GetScanSyncSettingsQuery : IQuery<ScanSyncSettingDto>;
