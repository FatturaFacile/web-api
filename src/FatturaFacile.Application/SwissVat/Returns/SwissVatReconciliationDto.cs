// <copyright file="SwissVatReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The reconciliation of a Swiss VAT return with the general ledger ("GET /api/v1/swiss-vat/returns/{id}/reconciliation").
/// </summary>
/// <param name="SwissVatReturnId">The return.</param>
/// <param name="PeriodFrom">The first day of the period (yyyy-MM-dd).</param>
/// <param name="PeriodTo">The last day of the period (yyyy-MM-dd).</param>
/// <param name="Matched">Whether every line matches.</param>
/// <param name="Lines">The lines.</param>
public sealed record SwissVatReconciliationDto(Guid SwissVatReturnId, string PeriodFrom, string PeriodTo, bool Matched, IReadOnlyList<SwissVatReconciliationLineDto> Lines);
