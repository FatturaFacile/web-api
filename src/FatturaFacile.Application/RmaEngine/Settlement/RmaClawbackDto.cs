// <copyright file="RmaClawbackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The proportional reversals of a settlement: the refunded share of the value of the original sale applies to the agent commissions accrued
/// on the invoice.
/// </summary>
/// <param name="Ratio">The refunded share of the original sale, from 0 to 1.</param>
/// <param name="CommissionEntries">The commission entries accrued on the invoice.</param>
/// <param name="LoyaltyPoints">The loyalty points to take back (always zero, no loyalty ledger exists).</param>
public sealed record RmaClawbackDto(decimal Ratio, int CommissionEntries, int LoyaltyPoints);
