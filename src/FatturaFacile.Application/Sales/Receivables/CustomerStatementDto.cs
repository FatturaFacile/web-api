// <copyright file="CustomerStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The account statement of a customer (Laravel "CustomerStatementService::build").
/// </summary>
/// <param name="Tenant">The company.</param>
/// <param name="Customer">The customer.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Period">The period.</param>
/// <param name="AsOf">The day the open items are measured.</param>
/// <param name="OpeningBalance">The balance before the period.</param>
/// <param name="Movements">The movements of the period.</param>
/// <param name="ClosingBalance">The balance at the end of the period.</param>
/// <param name="OpenItems">The open items.</param>
/// <param name="TotalOpen">The total open amount.</param>
/// <param name="TotalOverdue">The overdue amount.</param>
/// <param name="Aging">The aging of the customer.</param>
/// <param name="Credit">The credit summary.</param>
public sealed record CustomerStatementDto(
    StatementTenantDto Tenant,
    StatementCustomerDto Customer,
    string Currency,
    StatementPeriodDto Period,
    DateOnly AsOf,
    [property: FixedScaleDecimal(2)] decimal OpeningBalance,
    IReadOnlyList<LedgerMovementDto> Movements,
    [property: FixedScaleDecimal(2)] decimal ClosingBalance,
    IReadOnlyList<StatementOpenItemDto> OpenItems,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    ReceivablesAgingDto Aging,
    StatementCreditDto Credit);
