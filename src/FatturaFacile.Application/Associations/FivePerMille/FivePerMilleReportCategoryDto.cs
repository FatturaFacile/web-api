// <copyright file="FivePerMilleReportCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>What one category took of an allocation.</summary>
/// <param name="Code">The category code.</param>
/// <param name="Name">The category name.</param>
/// <param name="Amount">The amount.</param>
public sealed record FivePerMilleReportCategoryDto(string Code, string Name, decimal Amount);
