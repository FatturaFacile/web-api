// <copyright file="GetAuditLogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Reads a record of the register with its redacted prompt and response (Laravel "AuditLogController@show").
/// </summary>
/// <param name="Id">The record.</param>
public sealed record GetAuditLogQuery(Guid Id) : IQuery<AuditLogDto>;
