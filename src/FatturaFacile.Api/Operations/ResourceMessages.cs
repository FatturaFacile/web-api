// <copyright file="ResourceMessages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Api.Operations;

/// <summary>
/// Localized success messages of the CRUD endpoints (Laravel "api.list_retrieved", "api.created", ... with the
/// ":resource" label from "api.labels.*").
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class ResourceMessages(ITranslator translator)
{
    /// <summary>
    /// Builds the message of a CRUD action on a resource.
    /// </summary>
    /// <param name="action">The action key: "list_retrieved", "retrieved", "created", "updated" or "deleted".</param>
    /// <param name="resource">The resource label key under "api.labels".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The localized message, or an English fallback.</returns>
    public Task<string> ForResourceAsync(string action, string resource, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);
        return ForResourceCoreAsync(action, resource, cancellationToken);
    }

    /// <summary>
    /// Gets a translated message.
    /// </summary>
    /// <param name="key">The qualified key.</param>
    /// <param name="fallback">The English fallback.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The localized message, or the fallback.</returns>
    public async Task<string> TranslateAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<string> ForResourceCoreAsync(string action, string resource, CancellationToken cancellationToken)
    {
        var label = await TranslateAsync("api.labels." + resource, CultureInfo.InvariantCulture.TextInfo.ToTitleCase(resource), cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["resource"] = label };
        return await translator.TranslateAsync("api." + action, locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"{label} {action.Replace('_', ' ')} successfully";
    }
}
