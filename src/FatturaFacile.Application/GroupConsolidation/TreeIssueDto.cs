// <copyright file="TreeIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A problem of the ownership tree; the code is the suffix of a "CONS.CHECK" translation key.</summary>
public sealed record TreeIssueDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the node concerned.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the values of the translated text.</summary>
    public IReadOnlyDictionary<string, object?> Params { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);
}
