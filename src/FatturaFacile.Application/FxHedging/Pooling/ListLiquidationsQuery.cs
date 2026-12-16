// <copyright file="ListLiquidationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Lists the quarterly liquidations of a pool with their notes, the latest quarter first.</summary>
/// <param name="PoolId">The pool.</param>
public sealed record ListLiquidationsQuery(Guid PoolId) : IQuery<IReadOnlyList<LiquidationDto>>;
