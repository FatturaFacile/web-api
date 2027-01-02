// <copyright file="SectionReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Sections;

/// <summary>The accounts of the sections and the consolidated view.</summary>
/// <param name="Year">The year.</param>
/// <param name="Sections">The active sections.</param>
/// <param name="NotAssigned">What no section holds, so that the parts add up to the whole.</param>
/// <param name="Consolidated">The whole association.</param>
public sealed record SectionReportDto(int Year, IReadOnlyList<SectionAccountsDto> Sections, SectionFiguresDto NotAssigned, SectionFiguresDto Consolidated);
