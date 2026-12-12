// <copyright file="GetPaymentBatchXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Gets the pain.001 file of a payment batch: the frozen one once the batch is exported, a preview before.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record GetPaymentBatchXmlQuery(Guid BatchId) : IQuery<PaymentBatchFileDto>;
