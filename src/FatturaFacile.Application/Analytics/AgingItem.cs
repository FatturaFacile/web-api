// <copyright file="AgingItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A posted document with something left to settle.</summary>
/// <param name="ContactId">The counterparty.</param>
/// <param name="DueDate">The due date, or the document date without one.</param>
/// <param name="Currency">The currency of the document.</param>
/// <param name="ExchangeRate">The exchange rate stored on the document.</param>
/// <param name="Outstanding">The amount left, in the document currency.</param>
public sealed record AgingItem(Guid ContactId, DateOnly DueDate, string Currency, decimal? ExchangeRate, decimal Outstanding);
