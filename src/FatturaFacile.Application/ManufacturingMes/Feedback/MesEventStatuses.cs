// <copyright file="MesEventStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>The outcome of one event.</summary>
public static class MesEventStatuses
{
    /// <summary>Applied.</summary>
    public const string Applied = "applied";

    /// <summary>Already processed.</summary>
    public const string Duplicate = "duplicate";

    /// <summary>Older than what is stored.</summary>
    public const string Stale = "stale";

    /// <summary>Refused.</summary>
    public const string Rejected = "rejected";
}
