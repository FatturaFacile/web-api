// <copyright file="PreparedReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>The checked figures and entry of a return.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="ToStatus">The status the effect takes.</param>
/// <param name="BankFees">The bank fees.</param>
/// <param name="ProtestFees">The protest fees.</param>
/// <param name="Interest">The default interest.</param>
/// <param name="Recharged">The costs charged to the customer.</param>
/// <param name="Entry">The ledger entry.</param>
public sealed record PreparedReturn(string Kind, string ToStatus, decimal BankFees, decimal ProtestFees, decimal Interest, decimal Recharged, PortfolioEntry Entry)
{
    /// <summary>Gets the open item of the list the effect is in.</summary>
    public BillDiscountListItem? Item { get; init; }
}
