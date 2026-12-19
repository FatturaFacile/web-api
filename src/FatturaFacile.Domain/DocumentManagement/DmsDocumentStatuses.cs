// <copyright file="DmsDocumentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The statuses a document can be set to by hand.</summary>
public static class DmsDocumentStatuses
{
    /// <summary>The document is in use.</summary>
    public const string Active = "active";

    /// <summary>The document is kept but out of the way.</summary>
    public const string Archived = "archived";

    /// <summary>Gets every status a user can choose.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Archived];
}
