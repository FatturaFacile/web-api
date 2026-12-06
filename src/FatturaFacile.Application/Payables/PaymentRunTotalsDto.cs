// <copyright file="PaymentRunTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The totals of a payment run or of its plan, as two-decimal texts (Laravel "PaymentRunResource::totals").
/// </summary>
/// <param name="DebitTotal">The sum of the open amounts of the invoices.</param>
/// <param name="CreditNettedTotal">The credit notes offset.</param>
/// <param name="SkontoTotal">The cash discount taken.</param>
/// <param name="NetTotal">The cash to transfer.</param>
/// <param name="ItemsCount">The number of rows.</param>
/// <param name="TransfersCount">The number of transfers.</param>
public sealed record PaymentRunTotalsDto(string DebitTotal, string CreditNettedTotal, string SkontoTotal, string NetTotal, int ItemsCount, int TransfersCount);
