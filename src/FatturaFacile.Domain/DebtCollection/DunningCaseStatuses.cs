// <copyright file="DunningCaseStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The statuses of the dunning case of an open item.</summary>
public static class DunningCaseStatuses
{
    /// <summary>Being dunned.</summary>
    public const string Open = "open";

    /// <summary>A messa in mora was issued.</summary>
    public const string Enforcement = "enforcement";

    /// <summary>Settled.</summary>
    public const string Closed = "closed";
}
