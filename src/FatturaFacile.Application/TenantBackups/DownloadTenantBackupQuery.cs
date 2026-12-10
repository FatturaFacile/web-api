// <copyright file="DownloadTenantBackupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Downloads the plain, restorable ZIP of a completed backup (Laravel "TenantBackupController::download").
/// </summary>
/// <param name="Id">The backup.</param>
public sealed record DownloadTenantBackupQuery(Guid Id) : IQuery<BackupDownload>;
