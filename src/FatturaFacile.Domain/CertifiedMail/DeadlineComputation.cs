// <copyright file="DeadlineComputation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// The arithmetic end of a term and the date after the holiday roll forward.
/// </summary>
/// <param name="StartDate">The day of the notification.</param>
/// <param name="RawDueDate">The arithmetic due date.</param>
/// <param name="DueDate">The working day the term ends.</param>
/// <param name="CalendarAdjusted">Whether the calendar moved the date.</param>
public sealed record DeadlineComputation(DateOnly StartDate, DateOnly RawDueDate, DateOnly DueDate, bool CalendarAdjusted);
