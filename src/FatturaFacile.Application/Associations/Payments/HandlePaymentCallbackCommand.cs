// <copyright file="HandlePaymentCallbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Takes in the confirmation of an online payment.</summary>
/// <param name="Body">The raw body.</param>
/// <param name="Signature">The signature header.</param>
public sealed record HandlePaymentCallbackCommand(string Body, string? Signature) : IRequest<PaymentCallbackResultDto>;
