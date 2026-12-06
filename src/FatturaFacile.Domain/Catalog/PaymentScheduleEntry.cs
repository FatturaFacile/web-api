// <copyright file="PaymentScheduleEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// One due date of a computed payment schedule.
/// </summary>
/// <param name="Sequence">The 1-based position.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Percent">The share of the amount, in percent.</param>
/// <param name="Amount">The amount due, rounded to two decimals.</param>
public sealed record PaymentScheduleEntry(int Sequence, DateOnly DueDate, decimal Percent, decimal Amount);
