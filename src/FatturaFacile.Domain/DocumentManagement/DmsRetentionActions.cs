// <copyright file="DmsRetentionActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>What happens to a document when its retention time is over.</summary>
public static class DmsRetentionActions
{
    /// <summary>The document is archived.</summary>
    public const string Archive = "archive";

    /// <summary>The document is deleted.</summary>
    public const string Delete = "delete";

    /// <summary>Gets every action.</summary>
    public static IReadOnlyList<string> All { get; } = [Archive, Delete];
}
