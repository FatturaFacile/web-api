// <copyright file="ApprovePaymentProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Approves a payment proposal ("POST /api/v1/treasury/payment-proposals/{id}/approve"): someone other than its author checks that
/// the invoices still stand and that the suppliers can be paid, and the proposal becomes converted.
/// </summary>
/// <param name="PaymentProposalId">The proposal.</param>
public sealed record ApprovePaymentProposalCommand(Guid PaymentProposalId) : ICommand<PaymentProposalDto>, ITransactionalRequest;
