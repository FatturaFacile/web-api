// <copyright file="StockTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The record of a shop whose stock is aligned: the mapping of a product or a variant.
/// </summary>
/// <param name="EntityType">Whether the record is a product or a variant.</param>
/// <param name="RemoteId">The record in the shop.</param>
/// <param name="Extra">The platform specific ids learned when the record was published.</param>
public sealed record StockTarget(string EntityType, string RemoteId, IReadOnlyDictionary<string, string?> Extra);
