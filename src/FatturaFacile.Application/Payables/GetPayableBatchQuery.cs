// <copyright file="GetPayableBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets one payment batch.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record GetPayableBatchQuery(Guid BatchId) : IQuery<PayableBatchDto>;
