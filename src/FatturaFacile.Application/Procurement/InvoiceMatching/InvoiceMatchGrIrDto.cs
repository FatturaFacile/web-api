// <copyright file="InvoiceMatchGrIrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The GR/IR accounting of a matching run (Laravel "GrIrAccountingService::forRun"). The general ledger is not ported, so the
/// accrual and the clearing journal entries are always empty and only the expected amounts of the run are filled.
/// </summary>
/// <param name="Currency">The currency of the run.</param>
/// <param name="ExpectedClearingAmount">The accrual the run clears.</param>
/// <param name="ExpectedVarianceAmount">The part of the invoice that is not an accrual.</param>
/// <param name="AccruedAmount">The accrual booked by the goods receipts.</param>
/// <param name="ClearedAmount">The accrual cleared by the invoice.</param>
/// <param name="OpenBalance">The accrual still open.</param>
/// <param name="Receipts">The accrual journal entries of the goods receipts.</param>
/// <param name="Invoice">The journal entry of the invoice.</param>
public sealed record InvoiceMatchGrIrDto(
    string? Currency,
    string ExpectedClearingAmount,
    string ExpectedVarianceAmount,
    string AccruedAmount,
    string ClearedAmount,
    string OpenBalance,
    IReadOnlyList<object> Receipts,
    object? Invoice);
