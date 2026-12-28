// <copyright file="PosSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The settled payments of an order.</summary>
/// <param name="CashRounding">The signed Swiss cash rounding.</param>
/// <param name="ChangeGiven">The change.</param>
/// <param name="Tenders">The payments.</param>
public sealed record PosSettlement(decimal CashRounding, decimal ChangeGiven, IReadOnlyList<PosTender> Tenders);
