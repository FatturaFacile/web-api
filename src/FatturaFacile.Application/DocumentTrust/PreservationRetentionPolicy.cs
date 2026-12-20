// <copyright file="PreservationRetentionPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Tells how long a class of document is kept: the years of the settings of the company, or the default.</summary>
/// <param name="store">The settings store.</param>
public sealed class PreservationRetentionPolicy(PreservationSettingsStore store)
{
    /// <summary>Gets the term of a class of document.</summary>
    /// <param name="documentClass">The class of document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The years and where they come from.</returns>
    public async Task<PreservationRetentionTerm> TermAsync(string documentClass, CancellationToken cancellationToken)
    {
        var years = PreservationSettingsStore.YearsOf(await store.FindAsync(cancellationToken).ConfigureAwait(false));
        return years.TryGetValue(documentClass, out var configured)
            ? new PreservationRetentionTerm(configured, PreservationRetention.SettingsSource)
            : new PreservationRetentionTerm(PreservationRetention.DefaultYears, PreservationRetention.DefaultSource);
    }
}
