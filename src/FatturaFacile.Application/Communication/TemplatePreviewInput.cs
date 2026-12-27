// <copyright file="TemplatePreviewInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Communication;

/// <summary>A saved or typed template to preview.</summary>
public sealed class TemplatePreviewInput
{
    /// <summary>Gets the saved template.</summary>
    public Guid? TemplateId { get; init; }

    /// <summary>Gets the typed subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the typed text.</summary>
    public string? Body { get; init; }

    /// <summary>Gets the type of the document: invoice or quote.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? DocumentId { get; init; }

    /// <summary>Gets the variables sent explicitly.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Variables { get; init; }
}
