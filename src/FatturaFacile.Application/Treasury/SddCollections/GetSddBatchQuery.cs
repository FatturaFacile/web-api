// <copyright file="GetSddBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Shows a batch with its debits.</summary>
/// <param name="Id">The batch.</param>
public sealed record GetSddBatchQuery(Guid Id) : IQuery<SddCollectionBatchDto>;
