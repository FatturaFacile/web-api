// <copyright file="ScanSyncSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.ScanSync;

/// <summary>
/// The offline synchronisation settings of the company (Laravel "ScanSyncSettingResource").
/// </summary>
/// <param name="ConflictPolicy">The conflict policy applied to a refused offline event.</param>
/// <param name="Policies">The policies a scanner profile can choose from.</param>
/// <param name="UpdatedAt">When the settings were last saved; null while the default applies.</param>
public sealed record ScanSyncSettingDto(string ConflictPolicy, IReadOnlyList<string> Policies, DateTime? UpdatedAt);
