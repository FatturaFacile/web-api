// <copyright file="AgingReportRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// One open installment of the receivables aging report, before it is grouped by customer.
/// </summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Sequence">The number of the installment.</param>
/// <param name="DueDate">The due date; <see langword="null"/> when the installment has none.</param>
/// <param name="Open">The amount still to collect.</param>
/// <param name="DaysPastDue">The days past due on the report date.</param>
/// <param name="Bucket">The bucket the installment falls in.</param>
internal sealed record AgingReportRow(Invoice Invoice, int Sequence, DateOnly? DueDate, decimal Open, int DaysPastDue, string Bucket);
