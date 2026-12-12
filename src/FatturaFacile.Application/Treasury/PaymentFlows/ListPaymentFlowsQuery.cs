// <copyright file="ListPaymentFlowsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Lists the payment file flows.</summary>
public sealed record ListPaymentFlowsQuery : IQuery<IReadOnlyList<PaymentFlowDto>>;
