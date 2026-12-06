// <copyright file="LedgerUiCopy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// Reads the localized labels of the chart of accounts screens (Laravel "ChartOfAccountTemplateSeeder::localizedUiCopy"). The
/// labels are translations of the group <see cref="Group"/>, seeded for every supported locale, so the frontend ships no
/// chart of accounts copy of its own.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class LedgerUiCopy(ITranslator translator)
{
    /// <summary>
    /// The translation group of the labels.
    /// </summary>
    public const string Group = "general_ledger_ui";

    private const string Prefix = Group + ".";

    /// <summary>
    /// Gets the labels of a locale.
    /// </summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels by key (without the group prefix).</returns>
    public Task<IReadOnlyDictionary<string, string>> GetAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return GetCoreAsync(locale, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> GetCoreAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        var bundle = await translator.GetBundleAsync(locale, Group, cancellationToken).ConfigureAwait(false);
        return bundle
            .Where(pair => pair.Key.StartsWith(Prefix, StringComparison.Ordinal))
            .ToDictionary(pair => pair.Key[Prefix.Length..], pair => pair.Value, StringComparer.Ordinal);
    }
}
