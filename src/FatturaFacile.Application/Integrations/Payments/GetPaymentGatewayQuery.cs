// <copyright file="GetPaymentGatewayQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The gateway settings of the tenant.</summary>
public sealed record GetPaymentGatewayQuery : IRequest<PaymentGatewayDto>;
