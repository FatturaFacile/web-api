// <copyright file="GovSodViolationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of a segregation of duties violation.</summary>
public static class GovSodViolationStatuses
{
    /// <summary>The conflict exists and nothing covers it.</summary>
    public const string Open = "open";

    /// <summary>An active exception covers the conflict.</summary>
    public const string Excepted = "excepted";

    /// <summary>The conflict is gone.</summary>
    public const string Resolved = "resolved";
}
