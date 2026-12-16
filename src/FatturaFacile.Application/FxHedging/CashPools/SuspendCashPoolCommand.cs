// <copyright file="SuspendCashPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Suspends a pool that is not closed.</summary>
/// <param name="Id">The pool.</param>
public sealed record SuspendCashPoolCommand(Guid Id) : ICommand<CashPoolDto>;
