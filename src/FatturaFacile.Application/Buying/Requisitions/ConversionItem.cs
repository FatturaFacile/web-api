// <copyright file="ConversionItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A requisition line and the quantity to convert.
/// </summary>
/// <param name="RequisitionLineId">The requisition line.</param>
/// <param name="Quantity">The quantity to convert (required, greater than zero).</param>
public sealed record ConversionItem(Guid RequisitionLineId, decimal? Quantity);
