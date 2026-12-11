// <copyright file="CreditNotePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What a credit note would take back and what the order would hold open afterwards.
/// </summary>
/// <param name="Slices">The slices by VAT rate.</param>
/// <param name="CreditedNet">The net credited.</param>
/// <param name="CreditedVat">The VAT credited.</param>
/// <param name="CreditedGross">The gross credited.</param>
/// <param name="ResidualBeforeGross">The gross open on the order now.</param>
/// <param name="ResidualAfterGross">The gross open on the order after the credit note.</param>
/// <param name="AdvanceResidualAfterGross">The gross of the advance still deductible after the credit note.</param>
public sealed record CreditNotePreviewDto(
    IReadOnlyList<VatSlice> Slices,
    [property: FixedScaleDecimal(2)] decimal CreditedNet,
    [property: FixedScaleDecimal(2)] decimal CreditedVat,
    [property: FixedScaleDecimal(2)] decimal CreditedGross,
    [property: FixedScaleDecimal(2)] decimal ResidualBeforeGross,
    [property: FixedScaleDecimal(2)] decimal ResidualAfterGross,
    [property: FixedScaleDecimal(2)] decimal AdvanceResidualAfterGross);
