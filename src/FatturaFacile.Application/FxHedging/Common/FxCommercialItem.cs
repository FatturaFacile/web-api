// <copyright file="FxCommercialItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>The open amount of a commercial document a contract can be allocated to.</summary>
/// <param name="Currency">The currency of the document.</param>
/// <param name="Outstanding">The amount still open, in the currency of the document.</param>
/// <param name="Reference">The number of the document.</param>
/// <param name="DueDate">The due day, or the delivery day of an order.</param>
public sealed record FxCommercialItem(string Currency, decimal Outstanding, string? Reference, DateOnly? DueDate);
