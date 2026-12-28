// <copyright file="ToolDocumentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Tools;

/// <summary>A draft as sent by the client.</summary>
public sealed class ToolDocumentInput
{
    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the version of the payload shape.</summary>
    public int? SchemaVersion { get; init; }

    /// <summary>Gets the content: a JSON object whose property names are kept as sent.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the version of the draft the change is based on; required to update, ignored to create.</summary>
    public int? LockVersion { get; init; }
}
