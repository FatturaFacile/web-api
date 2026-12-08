// <copyright file="ItalianVatF24Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// An F24 payment as returned by the API.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="TaxCode">The codice tributo.</param>
/// <param name="AmountDue">The amount due.</param>
/// <param name="AmountPaid">The amount paid.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="PaidAt">The payment date.</param>
/// <param name="Reference">The reference.</param>
/// <param name="WithholdingSettlementId">The settlement.</param>
/// <param name="Status">The status.</param>
public sealed record ItalianVatF24Dto(
    Guid Id,
    int Year,
    int Month,
    string TaxCode,
    [property: FixedScaleDecimal(2)] decimal AmountDue,
    [property: FixedScaleDecimal(2)] decimal AmountPaid,
    DateOnly DueDate,
    DateOnly? PaidAt,
    [property: JsonPropertyName("f24_reference")] string? Reference,
    Guid? WithholdingSettlementId,
    string Status)
{
    /// <summary>Maps a payment.</summary>
    /// <param name="payment">The payment.</param>
    /// <returns>The DTO.</returns>
    public static ItalianVatF24Dto From(ItalianVatF24Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);
        return new ItalianVatF24Dto(
            payment.Id,
            payment.Year,
            payment.Month,
            payment.TaxCode,
            payment.AmountDue,
            payment.AmountPaid,
            payment.DueDate,
            payment.PaidAt,
            payment.Reference,
            payment.WithholdingSettlementId,
            payment.Status);
    }
}
