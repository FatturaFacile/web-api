// <copyright file="PaymentProposalResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// The outcome of the preparation of a payment proposal: the proposal, and the invoices that were left out.
/// </summary>
/// <param name="Proposal">The proposal with its invoices.</param>
/// <param name="Excluded">The invoices that met the criteria but could not be paid.</param>
public sealed record PaymentProposalResult(PaymentProposalDto Proposal, IReadOnlyList<PaymentProposalExclusionDto> Excluded);
