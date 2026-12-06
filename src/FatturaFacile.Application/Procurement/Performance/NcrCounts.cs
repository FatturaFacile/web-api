// <copyright file="NcrCounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The supplier defect non-conformance reports of a period by severity.
/// </summary>
/// <param name="Minor">The minor reports.</param>
/// <param name="Major">The major reports.</param>
/// <param name="Critical">The critical reports.</param>
public sealed record NcrCounts(int Minor, int Major, int Critical)
{
    /// <summary>
    /// Gets the counts of a supplier without any report.
    /// </summary>
    public static NcrCounts None { get; } = new(0, 0, 0);

    /// <summary>
    /// Gets the number of reports.
    /// </summary>
    public int Total => Minor + Major + Critical;
}
