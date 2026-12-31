// <copyright file="ToolDocumentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Tools;

/// <summary>The errors of the drafts.</summary>
public static class ToolDocumentErrors
{
    /// <summary>The draft does not exist, or belongs to another user.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NotFound() => new("tool_document_not_found", "Draft not found.", parameters: null);

    /// <summary>The tool does not exist or keeps no drafts.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException UnknownTool() => new("tool_unknown", "Unknown tool.", parameters: null);

    /// <summary>The draft was changed since it was read.</summary>
    /// <returns>The error.</returns>
    public static ConflictException Stale() => new("tool_document_stale", "The draft was changed in the meantime. Reload it and try again.");

    /// <summary>The user keeps too many drafts of this tool.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException TooMany() =>
        new("tool_document_limit", "Too many drafts for this tool. Delete some first.");
}
