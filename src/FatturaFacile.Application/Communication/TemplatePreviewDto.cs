// <copyright file="TemplatePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A live preview.</summary>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="Placeholders">The placeholders of subject and text.</param>
/// <param name="Unresolved">Those without a value, left as written.</param>
/// <param name="UsesSampleData">Whether sample values were used.</param>
/// <param name="Variables">The values used.</param>
public sealed record TemplatePreviewDto(
    string? Subject,
    string Body,
    IReadOnlyList<string> Placeholders,
    IReadOnlyList<string> Unresolved,
    bool UsesSampleData,
    IReadOnlyDictionary<string, string> Variables);
