// <copyright file="PayableSkontoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The cash-discount terms and opportunity of an invoice in the contract of the web client. An invoice whose deadline passed
/// still shows them (the savings it missed), so the client can tell an expired discount from none.
/// </summary>
/// <param name="Percent">The discount percentage.</param>
/// <param name="Deadline">The last day the discount applies.</param>
/// <param name="DaysRemaining">The days left to the deadline, negative once passed.</param>
/// <param name="Savings">The discount on the open amount.</param>
/// <param name="NetPayable">The open amount less the discount.</param>
/// <param name="Terms">The terms in words ("30 days, 2% within 10 days").</param>
public sealed record PayableSkontoDto(
    [property: FixedScaleDecimal(2)] decimal Percent,
    DateOnly Deadline,
    int DaysRemaining,
    [property: FixedScaleDecimal(2)] decimal Savings,
    [property: FixedScaleDecimal(2)] decimal NetPayable,
    string Terms);
