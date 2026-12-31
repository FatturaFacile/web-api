// <copyright file="RetailReservationLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line of an order asking to hold stock.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record RetailReservationLineInput(Guid? ProductId, decimal? Quantity);
