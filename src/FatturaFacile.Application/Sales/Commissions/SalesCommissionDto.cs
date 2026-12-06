// <copyright file="SalesCommissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// The commission earned on an invoice, as the invoicing API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="SalesRepresentativeId">The representative that earns the commission.</param>
/// <param name="SalesOrderId">The sales order of the commission.</param>
/// <param name="InvoiceId">The invoice the commission is earned on.</param>
/// <param name="BaseAmount">The net amount the commission is computed on.</param>
/// <param name="CommissionRate">The rate, in percent.</param>
/// <param name="CommissionAmount">The commission.</param>
/// <param name="Status">The status ("accrued", "approved" or "paid").</param>
/// <param name="PaidAt">The time of the payment.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CommissionStatementId">The statement that holds the commission.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record SalesCommissionDto(
    Guid Id,
    Guid SalesRepresentativeId,
    Guid? SalesOrderId,
    Guid? InvoiceId,
    [property: FixedScaleDecimal(2)] decimal BaseAmount,
    [property: FixedScaleDecimal(2)] decimal CommissionRate,
    [property: FixedScaleDecimal(2)] decimal CommissionAmount,
    string Status,
    DateTime? PaidAt,
    string? Notes,
    Guid? CommissionStatementId,
    DateTime? CreatedAt);
