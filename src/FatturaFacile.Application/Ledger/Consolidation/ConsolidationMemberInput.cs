// <copyright file="ConsolidationMemberInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A member of a consolidation group with the figures and rates a run translates them with.
/// </summary>
/// <param name="Member">The membership.</param>
/// <param name="Name">The name of the company.</param>
/// <param name="Ledger">The currency and balances of the company.</param>
/// <param name="ClosingRate">The rate of the balance sheet accounts into the group currency (1 for the group currency).</param>
/// <param name="AverageRate">The rate of the income statement accounts into the group currency (1 for the group currency).</param>
/// <param name="HistoricalRate">The rate the group fixed for the equity accounts, if any; without it they use the closing rate.</param>
public sealed record ConsolidationMemberInput(ConsolidationMember Member, string Name, MemberLedger Ledger, decimal ClosingRate, decimal AverageRate, decimal? HistoricalRate = null);
