// <copyright file="RestoreTenantBackupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Restores the tenant from one of its completed backups: the current data is replaced (Laravel "TenantBackupController::restore").
/// </summary>
/// <param name="Id">The backup.</param>
public sealed record RestoreTenantBackupCommand(Guid Id) : ICommand<TenantRestoreSummary>;
