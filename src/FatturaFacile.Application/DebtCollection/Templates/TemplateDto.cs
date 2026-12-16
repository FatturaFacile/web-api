// <copyright file="TemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Templates;

/// <summary>The text of a notice.</summary>
public sealed record TemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction the text is written for, or <see langword="null"/> for any.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the subject.</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Gets the body, with {{placeholders}}.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the text is a seeded default that the company has not overridden.</summary>
    public bool IsGlobal { get; init; }
}
