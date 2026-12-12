// <copyright file="ReturnPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>What registering a return would do.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="FromStatus">The status now.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="NominalAmount">The nominal.</param>
/// <param name="BankFeesAmount">The bank fees.</param>
/// <param name="ProtestFeesAmount">The protest fees.</param>
/// <param name="DefaultInterestAmount">The default interest.</param>
/// <param name="TotalRechargedAmount">The costs charged to the customer.</param>
/// <param name="ReopenedReceivableAmount">The receivable that opens again.</param>
/// <param name="FeesVatExempt">Whether the fees are outside VAT.</param>
/// <param name="Accounting">The ledger entry.</param>
/// <param name="ReopenedInstallments">The installments that open again.</param>
/// <param name="CastellettoReleasedAmount">The bank exposure released.</param>
/// <param name="SupplierItemsReopened">Whether supplier open items open again.</param>
/// <param name="CreditBlock">Whether the customer credit would be blocked.</param>
public sealed record ReturnPreviewDto(
    string Kind,
    string FromStatus,
    string ToStatus,
    decimal NominalAmount,
    decimal BankFeesAmount,
    decimal ProtestFeesAmount,
    decimal DefaultInterestAmount,
    decimal TotalRechargedAmount,
    decimal ReopenedReceivableAmount,
    bool FeesVatExempt,
    PortfolioAccountingDto Accounting,
    IReadOnlyList<ReopenedInstallmentPreviewDto> ReopenedInstallments,
    decimal CastellettoReleasedAmount,
    bool SupplierItemsReopened,
    bool CreditBlock);
