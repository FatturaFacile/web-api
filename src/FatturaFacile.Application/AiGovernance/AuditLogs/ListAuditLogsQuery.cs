// <copyright file="ListAuditLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Lists the register of the AI executions of the company, the newest first (Laravel "AuditLogController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters of the register.</param>
public sealed record ListAuditLogsQuery(GridRequest Grid, AuditLogFilter Filter) : IQuery<GridResult<AuditLogDto>>;
