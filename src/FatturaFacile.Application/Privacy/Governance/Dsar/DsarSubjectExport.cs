// <copyright file="DsarSubjectExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The personal data held about a data subject, per table, for the portable data package.
/// </summary>
/// <param name="Tables">The rows per table; each row maps a column to its value.</param>
public sealed record DsarSubjectExport(IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, object?>>> Tables)
{
    /// <summary>
    /// Gets an export without data.
    /// </summary>
    public static DsarSubjectExport Empty { get; } = new(new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, object?>>>(StringComparer.Ordinal));
}
