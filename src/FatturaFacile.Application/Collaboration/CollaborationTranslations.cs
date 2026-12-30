// <copyright file="CollaborationTranslations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The translated names of the collaboration record types.</summary>
public static class CollaborationTranslations
{
    /// <summary>Gets the name of a record type in the language of the request.</summary>
    /// <param name="translator">The translator.</param>
    /// <param name="source">The record type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name.</returns>
    public static Task<string> LabelOfAsync(this ITranslator translator, ICollaborationRecordSource source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(translator);
        ArgumentNullException.ThrowIfNull(source);
        return LabelOfCoreAsync(translator, source, cancellationToken);
    }

    private static async Task<string> LabelOfCoreAsync(ITranslator translator, ICollaborationRecordSource source, CancellationToken cancellationToken)
    {
        return await translator.TranslateAsync("collaboration.types." + source.Key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
            ?? source.Label;
    }
}
