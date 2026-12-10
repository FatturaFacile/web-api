// <copyright file="VerifyAuditChainQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Recomputes the hash chain of the register of the company (Laravel "AuditLogController@verify").
/// </summary>
public sealed record VerifyAuditChainQuery : IQuery<AuditChainDto>;
