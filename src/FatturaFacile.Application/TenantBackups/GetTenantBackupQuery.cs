// <copyright file="GetTenantBackupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Shows one backup of the tenant (Laravel "TenantBackupController::show").
/// </summary>
/// <param name="Id">The backup.</param>
public sealed record GetTenantBackupQuery(Guid Id) : IQuery<TenantBackupDto>;
