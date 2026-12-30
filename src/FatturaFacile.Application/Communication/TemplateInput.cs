// <copyright file="TemplateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A template sent by a client.</summary>
public sealed class TemplateInput
{
    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the language.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the text.</summary>
    public string? Body { get; init; }

    /// <summary>Gets a value indicating whether it is used.</summary>
    public bool? IsActive { get; init; }
}
