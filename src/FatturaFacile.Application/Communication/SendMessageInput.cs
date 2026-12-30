// <copyright file="SendMessageInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Communication;

/// <summary>A template message sent by a client.</summary>
public sealed class SendMessageInput
{
    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the recipient.</summary>
    public string? Recipient { get; init; }

    /// <summary>Gets the template code.</summary>
    public string? TemplateCode { get; init; }

    /// <summary>Gets the language.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the variables.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Variables { get; init; }
}
