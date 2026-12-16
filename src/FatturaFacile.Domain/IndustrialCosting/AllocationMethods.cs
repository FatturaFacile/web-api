// <copyright file="AllocationMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The algorithms of the secondary allocation.</summary>
public static class AllocationMethods
{
    /// <summary>The waterfall.</summary>
    public const string StepDown = "STEP_DOWN";

    /// <summary>The mutual services solved as a linear system.</summary>
    public const string ReciprocalMatrix = "RECIPROCAL_MATRIX";

    /// <summary>Gets all the methods.</summary>
    public static IReadOnlyList<string> All { get; } = [StepDown, ReciprocalMatrix];
}
