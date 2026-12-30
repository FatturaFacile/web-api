// <copyright file="ListTranslationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ListTranslationsQuery"/>.</summary>
/// <param name="dictionary">The dictionary.</param>
public sealed class ListTranslationsQueryHandler(ITranslationDictionaryReader dictionary) : IRequestHandler<ListTranslationsQuery, TranslationPageDto>
{
    /// <inheritdoc/>
    public Task<TranslationPageDto> Handle(ListTranslationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TranslationPageDto> HandleCoreAsync(ListTranslationsQuery request, CancellationToken cancellationToken)
    {
        var all = await dictionary.ReadAsync(LocaleCodes.Get(request.Locale!), cancellationToken).ConfigureAwait(false);
        IEnumerable<TranslationRowDto> rows = all;
        if (!string.IsNullOrWhiteSpace(request.Group))
        {
            rows = rows.Where(r => string.Equals(r.Group, request.Group, StringComparison.Ordinal));
        }

        if (request.Missing)
        {
            rows = rows.Where(r => r.IsMissing);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            rows = rows.Where(r => r.Key.Contains(request.Search, StringComparison.OrdinalIgnoreCase) || r.Value.Contains(request.Search, StringComparison.OrdinalIgnoreCase));
        }

        var matching = rows.ToList();
        var lastPage = Math.Max(1, (matching.Count + request.PerPage - 1) / request.PerPage);
        return new TranslationPageDto(
            [.. matching.Skip((int)Math.Min((long)(request.Page - 1) * request.PerPage, matching.Count)).Take(request.PerPage)],
            matching.Count,
            request.Page,
            request.PerPage,
            lastPage,
            all.Count(r => r.IsMissing),
            [.. all.Select(r => r.Group).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)]);
    }
}
