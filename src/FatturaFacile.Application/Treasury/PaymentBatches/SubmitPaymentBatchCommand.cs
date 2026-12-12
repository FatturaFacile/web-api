// <copyright file="SubmitPaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Submits a draft payment batch to the approval flow.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record SubmitPaymentBatchCommand(Guid BatchId) : ICommand<PaymentBatchDto>, ITransactionalRequest;
