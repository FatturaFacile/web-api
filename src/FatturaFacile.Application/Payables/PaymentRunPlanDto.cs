// <copyright file="PaymentRunPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// What a payment run with some criteria would contain (the response of the preview).
/// </summary>
/// <param name="Items">The rows.</param>
/// <param name="Offsets">The credit note offsets.</param>
/// <param name="Transfers">The transfers.</param>
/// <param name="Excluded">The invoices left out.</param>
/// <param name="Totals">The totals.</param>
public sealed record PaymentRunPlanDto(
    IReadOnlyList<PaymentRunPlanItemDto> Items,
    IReadOnlyList<PaymentRunOffsetDto> Offsets,
    IReadOnlyList<PaymentRunPlanTransferDto> Transfers,
    IReadOnlyList<PaymentRunExcludedDto> Excluded,
    PaymentRunTotalsDto Totals);
