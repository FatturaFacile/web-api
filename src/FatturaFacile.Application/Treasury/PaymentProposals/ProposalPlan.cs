// <copyright file="ProposalPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// The invoices a payment proposal covers, and the ones that were left out.
/// </summary>
/// <param name="Lines">The invoices to pay.</param>
/// <param name="Excluded">The invoices that met the criteria but could not be paid.</param>
public sealed record ProposalPlan(IReadOnlyList<PlannedProposalLine> Lines, IReadOnlyList<PaymentProposalExclusionDto> Excluded);
