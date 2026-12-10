// <copyright file="DeleteTenantBackupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Deletes a backup and its archive (Laravel "TenantBackupController::destroy"); a backup that is being generated is a conflict.
/// </summary>
/// <param name="Id">The backup.</param>
public sealed record DeleteTenantBackupCommand(Guid Id) : ICommand<Unit>;
