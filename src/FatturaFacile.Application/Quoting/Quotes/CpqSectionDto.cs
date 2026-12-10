// <copyright file="CpqSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A section of a quote revision.
/// </summary>
/// <param name="Id">The section.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="PageBreakBefore">Whether the section starts a new page.</param>
/// <param name="DiscountPercent">The discount in percent, with four decimals.</param>
/// <param name="SortOrder">The position.</param>
public sealed record CpqSectionDto(Guid Id, string Title, string? Description, bool PageBreakBefore, string DiscountPercent, int SortOrder);
