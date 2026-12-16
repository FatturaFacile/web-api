// <copyright file="GetCashPoolQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Shows a cash pool with its participants.</summary>
/// <param name="Id">The pool.</param>
public sealed record GetCashPoolQuery(Guid Id) : IQuery<CashPoolDetailDto>;
