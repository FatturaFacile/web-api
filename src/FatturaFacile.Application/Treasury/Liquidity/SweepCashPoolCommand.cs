// <copyright file="SweepCashPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Executes the cash concentration of a pool: every other active bank account of the same currency whose balance is above the floor of the
/// pool sends the excess to the header account.
/// </summary>
/// <param name="PoolId">The cash pool.</param>
public sealed record SweepCashPoolCommand(Guid PoolId) : ICommand<CashPoolSweepDto>, ITransactionalRequest;
