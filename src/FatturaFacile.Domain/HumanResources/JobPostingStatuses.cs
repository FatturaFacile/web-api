// <copyright file="JobPostingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a job posting.</summary>
public static class JobPostingStatuses
{
    /// <summary>The posting is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The posting accepts applications.</summary>
    public const string Open = "open";

    /// <summary>The posting is closed.</summary>
    public const string Closed = "closed";

    /// <summary>Gets the statuses a posting can be created with.</summary>
    public static IReadOnlyList<string> Creatable { get; } = [Draft, Open];
}
