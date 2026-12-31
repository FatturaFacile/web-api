// <copyright file="CommunicationTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A message template.</summary>
public sealed class CommunicationTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the text.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the placeholders of subject and text.</summary>
    public IReadOnlyList<string> Placeholders { get; init; } = [];
}
