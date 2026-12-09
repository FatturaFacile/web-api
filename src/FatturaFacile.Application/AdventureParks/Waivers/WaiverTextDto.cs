// <copyright file="WaiverTextDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The legal text of the waiver in the language of the page.
/// </summary>
/// <param name="VersionId">The version of the text.</param>
/// <param name="Locale">The language of the text.</param>
/// <param name="Template">The text.</param>
public sealed record WaiverTextDto(string VersionId, string Locale, WaiverTemplateDto Template);
