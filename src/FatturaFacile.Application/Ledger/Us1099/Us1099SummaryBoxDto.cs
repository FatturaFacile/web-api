// <copyright file="Us1099SummaryBoxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// The payments of a recipient in one box of a form during a year.
/// </summary>
/// <param name="FormType">The form.</param>
/// <param name="Box">The box.</param>
/// <param name="PaymentsCount">The number of payments.</param>
/// <param name="Amount">The total amount.</param>
/// <param name="Threshold">The amount from which the box must be reported.</param>
/// <param name="Reportable">Whether the total reaches the threshold.</param>
public sealed record Us1099SummaryBoxDto(string FormType, string Box, int PaymentsCount, string Amount, string Threshold, bool Reportable);
