// <copyright file="GetPaymentLinkQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>One payment link.</summary>
/// <param name="Id">The link.</param>
public sealed record GetPaymentLinkQuery(Guid Id) : IRequest<PaymentLinkDto>;
