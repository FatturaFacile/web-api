// <copyright file="IncidentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The states of an incident.</summary>
public static class IncidentStatuses
{
    /// <summary>Nobody took it yet.</summary>
    public const string Open = "open";

    /// <summary>Somebody is on it.</summary>
    public const string Acknowledged = "acknowledged";

    /// <summary>Over.</summary>
    public const string Resolved = "resolved";

    /// <summary>The list filter for open and acknowledged incidents.</summary>
    public const string Active = "active";

    /// <summary>The longest status.</summary>
    public const int MaxLength = 16;
}
