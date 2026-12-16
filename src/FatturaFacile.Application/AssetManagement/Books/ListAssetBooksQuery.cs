// <copyright file="ListAssetBooksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>Lists the parallel books of an asset, ordered by ledger type.</summary>
/// <param name="AssetId">The asset.</param>
public sealed record ListAssetBooksQuery(Guid AssetId) : IQuery<IReadOnlyList<AssetBookDto>>;
