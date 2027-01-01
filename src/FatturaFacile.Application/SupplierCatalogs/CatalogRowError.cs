// <copyright file="CatalogRowError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A line of a file that could not be read.</summary>
/// <param name="Row">The row.</param>
/// <param name="Code">The code.</param>
public sealed record CatalogRowError(int Row, string Code);
