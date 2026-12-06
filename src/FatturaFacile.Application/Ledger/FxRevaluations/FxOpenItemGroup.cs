// <copyright file="FxOpenItemGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// The open items of one side, one foreign currency and one control account: what is revalued together.
/// </summary>
/// <param name="Side">The side: receivable or payable.</param>
/// <param name="Currency">The foreign currency.</param>
/// <param name="AccountId">The control account the items were opened on.</param>
/// <param name="Open">The open amount in the foreign currency.</param>
/// <param name="Book">The book value in the accounting currency, at the historical rates.</param>
/// <param name="Items">The number of open items.</param>
public sealed record FxOpenItemGroup(string Side, string Currency, Guid AccountId, decimal Open, decimal Book, int Items);
