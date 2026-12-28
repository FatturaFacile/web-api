// <copyright file="RetailReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The quantity to give back from a line of the sale.</summary>
/// <param name="PosSaleItemId">The line of the sale.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record RetailReturnLineInput(Guid? PosSaleItemId, decimal? Quantity);
