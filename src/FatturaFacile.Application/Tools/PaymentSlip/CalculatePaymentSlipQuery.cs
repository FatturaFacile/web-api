// <copyright file="CalculatePaymentSlipQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Checks a payment slip; nothing is stored.</summary>
/// <param name="Input">What was entered.</param>
public sealed record CalculatePaymentSlipQuery(PaymentSlipInput Input) : IRequest<PaymentSlipDto>;
