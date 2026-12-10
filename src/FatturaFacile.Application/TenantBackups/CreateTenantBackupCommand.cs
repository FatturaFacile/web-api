// <copyright file="CreateTenantBackupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Creates a backup of the data of the tenant (Laravel "TenantBackupController::store"). There is no queue worker yet, so the archive
/// is built inside the request and the answer already carries the final state.
/// </summary>
public sealed record CreateTenantBackupCommand : ICommand<TenantBackupDto>;
