// <copyright file="ReceiveLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// A line of a receipt request: what the warehouse received of one return line.
/// </summary>
/// <param name="Id">The return line (required, must belong to the return).</param>
/// <param name="QuantityReceived">The received quantity (required, 0 or more, four decimals, at most the returned one).</param>
/// <param name="Condition">The corrected condition of the goods, or <see langword="null"/> to keep it.</param>
/// <param name="Restock">The corrected restock flag, or <see langword="null"/> to keep it.</param>
public sealed record ReceiveLineInput(Guid? Id, decimal? QuantityReceived, string? Condition, bool? Restock);
