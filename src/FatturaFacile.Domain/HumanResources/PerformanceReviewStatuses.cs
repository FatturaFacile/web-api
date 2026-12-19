// <copyright file="PerformanceReviewStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a performance review.</summary>
public static class PerformanceReviewStatuses
{
    /// <summary>The review was submitted and waits to be completed.</summary>
    public const string Submitted = "submitted";

    /// <summary>The review was completed.</summary>
    public const string Completed = "completed";
}
