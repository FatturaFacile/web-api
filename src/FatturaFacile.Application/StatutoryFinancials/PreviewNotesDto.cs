// <copyright file="PreviewNotesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The notes of the preview.</summary>
/// <param name="Tables">The quantitative tables.</param>
/// <param name="Sections">The narrative sections.</param>
public sealed record PreviewNotesDto(JsonObject Tables, IReadOnlyList<NarrativeSectionDto> Sections);
