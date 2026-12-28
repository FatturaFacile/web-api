// <copyright file="PosCategoryRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A product category.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="ParentId">The parent category.</param>
public sealed record PosCategoryRow(Guid Id, string Name, Guid? ParentId);
