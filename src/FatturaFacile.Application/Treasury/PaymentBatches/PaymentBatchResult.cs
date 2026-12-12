// <copyright file="PaymentBatchResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// A payment batch with its payments.
/// </summary>
/// <param name="Batch">The batch.</param>
/// <param name="Lines">The payments.</param>
public sealed record PaymentBatchResult(PaymentBatch Batch, IReadOnlyList<PaymentLine> Lines);
