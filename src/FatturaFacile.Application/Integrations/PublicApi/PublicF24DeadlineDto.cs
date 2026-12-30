// <copyright file="PublicF24DeadlineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>An unpaid F24 form.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="PaymentDate">The payment date.</param>
/// <param name="Overdue">Whether the date has passed.</param>
/// <param name="Status">The status.</param>
/// <param name="Taxpayer">The taxpayer.</param>
/// <param name="TotalDebit">The debit total.</param>
/// <param name="TotalCredit">The credit total.</param>
/// <param name="TotalPayable">The amount to pay.</param>
public sealed record PublicF24DeadlineDto(
    Guid Id,
    DateOnly PaymentDate,
    bool Overdue,
    string Status,
    string Taxpayer,
    [property: FixedScaleDecimal(2)] decimal TotalDebit,
    [property: FixedScaleDecimal(2)] decimal TotalCredit,
    [property: FixedScaleDecimal(2)] decimal TotalPayable);
