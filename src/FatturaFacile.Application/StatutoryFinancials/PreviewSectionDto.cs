// <copyright file="PreviewSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A statement of the preview.</summary>
/// <param name="Statement">The statement.</param>
/// <param name="Title">The heading.</param>
/// <param name="Rows">The lines.</param>
public sealed record PreviewSectionDto(string Statement, string Title, IReadOnlyList<PreviewRowDto> Rows);
