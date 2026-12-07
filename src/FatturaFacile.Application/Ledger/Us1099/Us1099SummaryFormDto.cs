// <copyright file="Us1099SummaryFormDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// What has to be reported on a form during a year.
/// </summary>
/// <param name="FormType">The form.</param>
/// <param name="RecipientsCount">The number of recipients that have a reportable box on the form.</param>
/// <param name="Amount">The total of the reportable boxes of the form.</param>
public sealed record Us1099SummaryFormDto(string FormType, int RecipientsCount, string Amount);
