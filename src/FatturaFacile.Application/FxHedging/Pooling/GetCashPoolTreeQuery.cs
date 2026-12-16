// <copyright file="GetCashPoolTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Reads the hierarchy of a pool: master account, participants, balances, pooling mode and safe harbour badges.</summary>
/// <param name="PoolId">The pool.</param>
/// <param name="AsOf">The day of the balances, as sent; today when it is left out.</param>
public sealed record GetCashPoolTreeQuery(Guid PoolId, string? AsOf) : IQuery<CashPoolTreeDto>;
