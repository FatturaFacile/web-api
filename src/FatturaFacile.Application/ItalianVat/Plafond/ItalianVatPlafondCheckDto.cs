// <copyright file="ItalianVatPlafondCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Whether a sale without VAT is covered by a declaration of intent.
/// </summary>
/// <param name="Covered">Whether the sale is covered.</param>
/// <param name="ErrorCode">Why it is not.</param>
/// <param name="DeclarationId">The declaration that covers (or refuses) the sale.</param>
/// <param name="ProtocolNumber">Its protocol number.</param>
/// <param name="Plafond">Its ceiling.</param>
/// <param name="Consumed">Its consumed amount.</param>
/// <param name="Residual">What is left.</param>
/// <param name="Requested">The requested amount.</param>
/// <param name="ResidualAfter">What would be left after the sale (negative when not covered).</param>
public sealed record ItalianVatPlafondCheckDto(
    bool Covered,
    string? ErrorCode,
    Guid? DeclarationId,
    string? ProtocolNumber,
    [property: FixedScaleDecimal(2)] decimal? Plafond,
    [property: FixedScaleDecimal(2)] decimal? Consumed,
    [property: FixedScaleDecimal(2)] decimal? Residual,
    [property: FixedScaleDecimal(2)] decimal Requested,
    [property: FixedScaleDecimal(2)] decimal? ResidualAfter);
