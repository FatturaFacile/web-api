// <copyright file="PreparedPaymentFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>A payment file body that passed the rules of its flow.</summary>
/// <param name="Flow">The flow.</param>
/// <param name="Account">The bank account.</param>
/// <param name="Draft">The header of the batch.</param>
/// <param name="Lines">The payments.</param>
public sealed record PreparedPaymentFlow(PaymentFlowDefinition Flow, BankAccount Account, PaymentBatchDraft Draft, IReadOnlyList<PaymentLineDraft> Lines);
