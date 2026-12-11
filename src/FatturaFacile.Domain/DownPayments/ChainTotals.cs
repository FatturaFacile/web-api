// <copyright file="ChainTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The totals of a down-payment chain, derived from its links and deposits.
/// </summary>
/// <param name="ContractNet">The net of the source.</param>
/// <param name="ContractVat">The VAT of the source.</param>
/// <param name="AdvanceNet">The net of the advance invoices.</param>
/// <param name="AdvanceVat">The VAT of the advance invoices.</param>
/// <param name="CreditedGross">The gross taken back by credit notes.</param>
/// <param name="EarnestHeld">The earnest money held.</param>
/// <param name="SecurityHeld">The security deposits held.</param>
/// <param name="ResidualGross">The gross still open on the order.</param>
public sealed record ChainTotals(
    decimal ContractNet,
    decimal ContractVat,
    decimal AdvanceNet,
    decimal AdvanceVat,
    decimal CreditedGross,
    decimal EarnestHeld,
    decimal SecurityHeld,
    decimal ResidualGross);
