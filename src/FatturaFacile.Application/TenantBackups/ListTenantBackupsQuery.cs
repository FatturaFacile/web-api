// <copyright file="ListTenantBackupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Lists the backups of the tenant as a grid page, newest first (Laravel "TenantBackupController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTenantBackupsQuery(GridRequest Grid) : IQuery<GridResult<TenantBackupDto>>;
