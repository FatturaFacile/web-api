// <copyright file="ClassificationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The amounts by line that the classification builds up.</summary>
public sealed class ClassificationResult
{
    private readonly Dictionary<string, List<AccountSourceDto>> _sources = [with(StringComparer.Ordinal)];

    /// <summary>Gets the balance sheet amounts by line.</summary>
    public IDictionary<string, decimal> BalanceLeaves { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the income statement amounts by line.</summary>
    public IDictionary<string, decimal> IncomeLeaves { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the accounts that change side.</summary>
    public IList<BifrontAccountDto> Bifront { get; } = [];

    /// <summary>Gets the accounts without a rule.</summary>
    public IList<UnmappedAccountDto> Unmapped { get; } = [];

    /// <summary>Gets the accounts of every line.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<AccountSourceDto>> Sources =>
        _sources.ToDictionary(p => p.Key, p => (IReadOnlyList<AccountSourceDto>)p.Value, StringComparer.Ordinal);

    /// <summary>Records an account behind a line.</summary>
    /// <param name="line">The line.</param>
    /// <param name="source">The account.</param>
    public void AddSource(string line, AccountSourceDto source)
    {
        if (!_sources.TryGetValue(line, out var list))
        {
            _sources[line] = list = [];
        }

        list.Add(source);
    }
}
