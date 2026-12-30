// <copyright file="PosLotRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A lot in stock.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ProductId">The product.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="ExpirationDate">The expiry date.</param>
/// <param name="Quantity">The quantity on hand.</param>
public sealed record PosLotRow(Guid Id, Guid ProductId, string LotNumber, DateOnly? ExpirationDate, decimal Quantity);
