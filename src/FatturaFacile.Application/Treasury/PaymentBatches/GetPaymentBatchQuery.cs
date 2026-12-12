// <copyright file="GetPaymentBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Shows one payment batch with its payments.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record GetPaymentBatchQuery(Guid BatchId) : IQuery<PaymentBatchDto>;
