// <copyright file="SrmSpendDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The spend figures of the SRM dashboard: the five largest groups.
/// </summary>
/// <param name="BySupplier">The five suppliers with the largest spend.</param>
/// <param name="ByCategory">The five supplier categories with the largest spend.</param>
public sealed record SrmSpendDto(IReadOnlyList<SpendRowDto> BySupplier, IReadOnlyList<SpendRowDto> ByCategory);
