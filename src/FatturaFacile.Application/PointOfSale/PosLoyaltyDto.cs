// <copyright file="PosLoyaltyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The loyalty points of a customer.</summary>
/// <param name="CardNumber">The card.</param>
/// <param name="Points">The points.</param>
/// <param name="PointValue">The value of one point.</param>
/// <param name="CurrencyValue">The value of the points.</param>
public sealed record PosLoyaltyDto(string CardNumber, decimal Points, decimal PointValue, decimal CurrencyValue);
