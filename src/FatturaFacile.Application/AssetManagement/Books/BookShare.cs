// <copyright file="BookShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>The share of a book that a disposal derecognises.</summary>
/// <param name="Cost">The cost of the share.</param>
/// <param name="AccumulatedDepreciation">The accumulated depreciation of the share.</param>
/// <param name="NetBookValue">The net book value of the share.</param>
public sealed record BookShare(decimal Cost, decimal AccumulatedDepreciation, decimal NetBookValue);
