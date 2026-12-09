// <copyright file="WaiverTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The paragraphs and the rules of the waiver.
/// </summary>
/// <param name="Title">The title.</param>
/// <param name="BodyHtmlParagraphs">The paragraphs.</param>
/// <param name="Rules">The rules the signer accepts.</param>
public sealed record WaiverTemplateDto(string Title, IReadOnlyList<string> BodyHtmlParagraphs, IReadOnlyList<string> Rules);
