// <copyright file="AdrLoadItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// A product and quantity of a load to assess.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record AdrLoadItem(Guid ProductId, decimal Quantity);
