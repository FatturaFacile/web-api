// <copyright file="ApprovePaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Records the approval of the authenticated signatory on a payment batch that waits for it.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record ApprovePaymentBatchCommand(Guid BatchId) : ICommand<PaymentBatchDto>, ITransactionalRequest;
