// <copyright file="PlanStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The outcomes of the plan capture.</summary>
public static class PlanStatuses
{
    /// <summary>The plan was captured.</summary>
    public const string Available = "available";

    /// <summary>The plan was not requested or the statement cannot be explained.</summary>
    public const string Skipped = "skipped";

    /// <summary>The database has no plan support.</summary>
    public const string Unsupported = "unsupported";

    /// <summary>The plan request failed.</summary>
    public const string Failed = "failed";
}
