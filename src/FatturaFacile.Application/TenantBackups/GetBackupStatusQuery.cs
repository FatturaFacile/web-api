// <copyright file="GetBackupStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Reads the backup and disaster recovery status of the tenant (Laravel "TenantBackupController::status").
/// </summary>
public sealed record GetBackupStatusQuery : IQuery<BackupStatusDto>;
