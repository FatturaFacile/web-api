// <copyright file="RebateProposalTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The figures and the way of execution of a settlement proposal.
/// </summary>
/// <param name="Amount">The open rebate, net of VAT.</param>
/// <param name="TaxRate">The VAT rate, or <see langword="null"/> for a set-off without VAT.</param>
/// <param name="TaxAmount">The VAT.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExecutionMode">The way the proposal is executed, see <see cref="RebateExecutionModes"/>.</param>
/// <param name="PassiveInvoiceId">The supplier invoice to set the rebate off against, for a set-off.</param>
/// <param name="ProposedOn">The day of the proposal.</param>
public sealed record RebateProposalTerms(decimal Amount, decimal? TaxRate, decimal TaxAmount, string Currency, string ExecutionMode, Guid? PassiveInvoiceId, DateOnly ProposedOn);
