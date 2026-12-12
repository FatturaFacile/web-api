// <copyright file="RebateSettlementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A row of the analytical breakdown of a settlement proposal (Laravel "SettlementLineResource").
/// </summary>
/// <param name="Id">The row.</param>
/// <param name="LineType">The kind of row: invoice, credit note, contribution or bonus.</param>
/// <param name="PassiveInvoiceId">The supplier invoice, if the row is one.</param>
/// <param name="Reference">The invoice number, the description of the contribution or the code of the agreement.</param>
/// <param name="ReferenceDate">The date of the reference.</param>
/// <param name="NetAmount">The net amount the rebate was computed on.</param>
/// <param name="RebateAmount">The share of the rebate.</param>
public sealed record RebateSettlementLineDto(
    Guid Id,
    string LineType,
    Guid? PassiveInvoiceId,
    string? Reference,
    DateOnly? ReferenceDate,
    decimal NetAmount,
    decimal RebateAmount);
