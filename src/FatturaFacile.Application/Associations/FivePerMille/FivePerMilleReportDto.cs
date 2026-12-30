// <copyright file="FivePerMilleReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>The use of an allocation of the 5x1000.</summary>
/// <param name="Allocation">The allocation.</param>
/// <param name="Categories">The amounts by category, ordered by code.</param>
/// <param name="Spent">The total spent.</param>
/// <param name="Remaining">What is left.</param>
public sealed record FivePerMilleReportDto(
    FivePerMilleReportHeaderDto Allocation,
    IReadOnlyList<FivePerMilleReportCategoryDto> Categories,
    decimal Spent,
    decimal Remaining);
