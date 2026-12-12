// <copyright file="GetPaymentProposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Shows a payment proposal with its invoices ("GET /api/v1/treasury/payment-proposals/{id}").
/// </summary>
/// <param name="PaymentProposalId">The proposal.</param>
public sealed record GetPaymentProposalQuery(Guid PaymentProposalId) : IQuery<PaymentProposalDto>;
