// <copyright file="FxSettlementContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// The settlement of a share of a derivative (Laravel "SettlementAccountingContext"). The share is the settled fraction of the notional, from
/// above zero to one; the cash result is signed (positive: the company receives the settlement amount).
/// </summary>
/// <param name="Purpose">The accounting designation.</param>
/// <param name="Share">The settled fraction.</param>
/// <param name="CarryingAmount">The carrying amount of the whole derivative.</param>
/// <param name="EffectivePortion">The effective portion of the whole derivative.</param>
/// <param name="CashResult">The cash result of the share.</param>
/// <param name="Description">The description of the lines.</param>
public sealed record FxSettlementContext(string Purpose, decimal Share, decimal CarryingAmount, decimal EffectivePortion, decimal CashResult, string Description);
