// <copyright file="GetLiquidityBufferQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// Shows the cash the company can use ("GET /api/v1/treasury/positions/buffer").
/// </summary>
public sealed record GetLiquidityBufferQuery : IQuery<LiquidityBufferDto>;
