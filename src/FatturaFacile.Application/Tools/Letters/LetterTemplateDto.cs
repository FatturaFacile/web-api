// <copyright file="LetterTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>The texts of a template in one language; "[...]" marks what the writer fills in.</summary>
/// <param name="Id">The identifier, see <see cref="LetterTemplateIds"/>.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="Salutation">The salutation, empty for a certificate.</param>
/// <param name="Closing">The closing formula, empty for a certificate.</param>
public sealed record LetterTemplateDto(string Id, string Subject, string Body, string Salutation, string Closing);
