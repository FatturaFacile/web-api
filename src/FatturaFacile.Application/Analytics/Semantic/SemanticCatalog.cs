// <copyright file="SemanticCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The allow list of the semantic layer and who may read which part of it.</summary>
/// <param name="sources">The datasets.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The company.</param>
/// <param name="translator">The translations.</param>
public sealed class SemanticCatalog(
    IEnumerable<ISemanticSource> sources,
    IModuleAccessGate gate,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    ITranslator translator)
{
    private const string LabelRoot = "analytics.semantic.";

    private readonly Dictionary<string, ISemanticSource> _sources = sources.ToDictionary(s => s.Dataset.Key, StringComparer.Ordinal);

    /// <summary>Whether a dataset exists.</summary>
    /// <param name="key">The key.</param>
    /// <returns><see langword="true"/> when it exists.</returns>
    public bool Contains(string key) => _sources.ContainsKey(key);

    /// <summary>Gets a dataset the caller may read, without the fields the caller may not see.</summary>
    /// <param name="key">The key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source and the restricted dataset.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the key is unknown.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">When the caller cannot read its module.</exception>
    public async Task<(ISemanticSource Source, SemanticDataset Dataset)> ReadableAsync(string key, CancellationToken cancellationToken)
    {
        var source = _sources.GetValueOrDefault(key) ?? throw AnalyticsErrors.UnknownDataset();
        var restricted = await RestrictAsync(source.Dataset, cancellationToken).ConfigureAwait(false);
        return restricted is null ? throw AnalyticsErrors.DatasetForbidden() : (source, restricted);
    }

    /// <summary>Lists the datasets the caller may read.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The restricted datasets, localised.</returns>
    public async Task<IReadOnlyList<SemanticDataset>> ReadableAsync(CancellationToken cancellationToken)
    {
        var result = new List<SemanticDataset>(_sources.Count);
        foreach (var source in _sources.Values)
        {
            if (await RestrictAsync(source.Dataset, cancellationToken).ConfigureAwait(false) is { } dataset)
            {
                result.Add(await LocalizeAsync(dataset, locale: null, cancellationToken).ConfigureAwait(false));
            }
        }

        return result;
    }

    /// <summary>Translates the labels of a dataset.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="locale">The language; <see langword="null"/> for the language of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dataset with translated labels.</returns>
    public Task<SemanticDataset> LocalizeAsync(SemanticDataset dataset, LocaleCode? locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        return TranslateAsync(dataset, locale, cancellationToken);
    }

    /// <summary>Translates a word of the reports.</summary>
    /// <param name="key">The key under "analytics.semantic.".</param>
    /// <param name="fallback">The English text.</param>
    /// <param name="locale">The language; <see langword="null"/> for the language of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public async Task<string> TextAsync(string key, string fallback, LocaleCode? locale, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(LabelRoot + key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<SemanticDataset> TranslateAsync(SemanticDataset dataset, LocaleCode? locale, CancellationToken cancellationToken)
    {
        var dimensions = new List<SemanticDimension>(dataset.Dimensions.Count);
        foreach (var dimension in dataset.Dimensions)
        {
            var label = await TextAsync("field." + (dimension.LabelKey ?? dimension.Key), dimension.Label, locale, cancellationToken).ConfigureAwait(false);
            dimensions.Add(dimension with { Label = label });
        }

        var measures = new List<SemanticMeasure>(dataset.Measures.Count);
        foreach (var measure in dataset.Measures)
        {
            var label = await TextAsync("field." + (measure.LabelKey ?? measure.Key), measure.Label, locale, cancellationToken).ConfigureAwait(false);
            measures.Add(measure with { Label = label });
        }

        var prefix = "dataset." + dataset.Key;
        return dataset with
        {
            Label = await TextAsync(prefix + ".label", dataset.Label, locale, cancellationToken).ConfigureAwait(false),
            Description = await TextAsync(prefix + ".description", dataset.Description, locale, cancellationToken).ConfigureAwait(false),
            Dimensions = dimensions,
            Measures = measures,
        };
    }

    private async Task<SemanticDataset?> RestrictAsync(SemanticDataset dataset, CancellationToken cancellationToken)
    {
        if (!await AllowsAsync(dataset.Module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var all = !dataset.Measures.Any(m => m.RequiresWrite)
            || await AllowsAsync(dataset.Module, ModuleAccessLevel.Write, cancellationToken).ConfigureAwait(false);
        return all ? dataset : dataset with { Measures = [.. dataset.Measures.Where(m => !m.RequiresWrite)] };
    }

    private Task<bool> AllowsAsync(string module, ModuleAccessLevel level, CancellationToken cancellationToken) =>
        gate.AllowsAsync(currentUser.UserId, tenants.TenantId, module, level, cancellationToken);
}
