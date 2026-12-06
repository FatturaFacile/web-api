// <copyright file="ListRetentionRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Lists the retention rules with the latest runs ("GET /api/v1/privacy/retention-rules").
/// </summary>
public sealed record ListRetentionRulesQuery : IQuery<RetentionRulesOverviewDto>;
