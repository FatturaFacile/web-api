// <copyright file="PlanTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The totals of a payment run plan.
/// </summary>
/// <param name="DebitTotal">The sum of the open amounts of the invoices.</param>
/// <param name="CreditNettedTotal">The credit notes offset.</param>
/// <param name="SkontoTotal">The cash discount taken.</param>
/// <param name="NetTotal">The cash to transfer.</param>
/// <param name="ItemsCount">The rows of the run.</param>
/// <param name="TransfersCount">The transfers of the run.</param>
public sealed record PlanTotals(decimal DebitTotal, decimal CreditNettedTotal, decimal SkontoTotal, decimal NetTotal, int ItemsCount, int TransfersCount);
