// <copyright file="ListQcRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Lists the incoming quality-control protocols ("GET /api/v1/goods-receipts/qc-rules").
/// </summary>
public sealed record ListQcRulesQuery : IQuery<IReadOnlyList<QcRuleDto>>;
