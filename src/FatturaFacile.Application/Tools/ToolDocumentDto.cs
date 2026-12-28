// <copyright file="ToolDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Tools;

/// <summary>A draft with its content.</summary>
public sealed class ToolDocumentDto : ToolDocumentSummaryDto
{
    /// <summary>Gets the content.</summary>
    public JsonElement Payload { get; init; }
}
