// <copyright file="ToolDocumentLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools;

/// <summary>The size limits of a draft.</summary>
public static class ToolDocumentLimits
{
    /// <summary>The longest title, in characters.</summary>
    public const int TitleLength = 200;

    /// <summary>The largest payload, in bytes of its UTF-8 JSON text.</summary>
    public const int PayloadBytes = 512 * 1024;

    /// <summary>The highest payload shape version.</summary>
    public const int SchemaVersion = 1000;

    /// <summary>The most drafts a user can keep per tool.</summary>
    public const int DocumentsPerTool = 5000;

    /// <summary>The largest page of the list.</summary>
    public const int PageSize = 100;
}
