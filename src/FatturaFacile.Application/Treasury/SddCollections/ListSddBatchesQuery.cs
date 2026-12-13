// <copyright file="ListSddBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Lists the collection batches, latest collection date first.</summary>
/// <param name="Status">The status to keep.</param>
public sealed record ListSddBatchesQuery(string? Status) : IQuery<IReadOnlyList<SddCollectionBatchDto>>;
