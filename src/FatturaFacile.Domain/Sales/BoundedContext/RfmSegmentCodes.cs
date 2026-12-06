// <copyright file="RfmSegmentCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "RfmSegmentCodes".
/// </summary>
public static class RfmSegmentCodes
{
    /// <summary>
    /// The code "champions".
    /// </summary>
    public const string Champions = "champions";

    /// <summary>
    /// The code "loyal".
    /// </summary>
    public const string Loyal = "loyal";

    /// <summary>
    /// The code "at_risk".
    /// </summary>
    public const string AtRisk = "at_risk";

    /// <summary>
    /// The code "hibernating".
    /// </summary>
    public const string Hibernating = "hibernating";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Champions, Loyal, AtRisk, Hibernating];
}
