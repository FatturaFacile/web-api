// <copyright file="ReclassificationReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The stored reclassification of a dossier.</summary>
public sealed record ReclassificationReport
{
    /// <summary>Gets the exact income statement amounts by line of the total cost scheme.</summary>
    public IReadOnlyDictionary<string, decimal> IncomeLeaves { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the accounts that change side.</summary>
    public IReadOnlyList<BifrontAccountDto> Bifront { get; init; } = [];

    /// <summary>Gets the accounts without a rule.</summary>
    public IReadOnlyList<UnmappedAccountDto> Unmapped { get; init; } = [];

    /// <summary>Gets the accounts of every line.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<AccountSourceDto>> Sources { get; init; } =
        new Dictionary<string, IReadOnlyList<AccountSourceDto>>(StringComparer.Ordinal);

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<ReclassificationWarningDto> Warnings { get; init; } = [];
}
