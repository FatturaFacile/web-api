// <copyright file="GetBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Gets a batch with its notices.</summary>
/// <param name="Id">The batch.</param>
public sealed record GetBatchQuery(Guid Id) : IQuery<BatchDto>;
