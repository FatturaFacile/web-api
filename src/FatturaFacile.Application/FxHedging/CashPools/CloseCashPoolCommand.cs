// <copyright file="CloseCashPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Closes a pool that is not closed.</summary>
/// <param name="Id">The pool.</param>
public sealed record CloseCashPoolCommand(Guid Id) : ICommand<CashPoolDto>;
