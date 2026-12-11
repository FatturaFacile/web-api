// <copyright file="DepositResolutionPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The accounting of a way out of a held deposit, for the resolution wizard.
/// </summary>
/// <param name="Resolution">The resolution.</param>
/// <param name="VatApplies">Whether the way out bears VAT (the imputation to the price).</param>
/// <param name="Lines">The lines it will post.</param>
/// <param name="PenaltyAmount">The penalty of a double refund.</param>
public sealed record DepositResolutionPreviewDto(
    string Resolution,
    bool VatApplies,
    IReadOnlyList<JournalPreviewLineDto> Lines,
    [property: FixedScaleDecimal(2)] decimal PenaltyAmount);
