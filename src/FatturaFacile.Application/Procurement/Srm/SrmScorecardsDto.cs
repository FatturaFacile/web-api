// <copyright file="SrmScorecardsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Performance;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The best and the worst rated suppliers of the SRM dashboard.
/// </summary>
/// <param name="Top">The five best rated suppliers.</param>
/// <param name="Bottom">The five worst rated suppliers, the worst first.</param>
public sealed record SrmScorecardsDto(IReadOnlyList<SrmSupplierRatingDto> Top, IReadOnlyList<SrmSupplierRatingDto> Bottom);
