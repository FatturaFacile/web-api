// <copyright file="IntercompanyMatrixCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The reciprocal balances of an ordered pair of entities.
/// </summary>
public sealed record IntercompanyMatrixCellDto
{
    /// <summary>Gets the issuing entity.</summary>
    public Guid EntityATenantId { get; init; }

    /// <summary>Gets the receiving entity.</summary>
    public Guid EntityBTenantId { get; init; }

    /// <summary>Gets what the first is owed, in group currency.</summary>
    public string ReceivableA { get; init; } = string.Empty;

    /// <summary>Gets what the second owes, in group currency.</summary>
    public string PayableB { get; init; } = string.Empty;

    /// <summary>Gets the difference.</summary>
    public string Difference { get; init; } = string.Empty;

    /// <summary>Gets the open anomalies of the latest batch of the date, by type.</summary>
    public IReadOnlyDictionary<string, int> AnomalyCounts { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets "matched" or "difference".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of open issued documents.</summary>
    public int OpenItems { get; init; }
}
