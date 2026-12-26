// <copyright file="SearchCustomFieldReferencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="SearchCustomFieldReferencesQuery"/>.</summary>
/// <param name="references">The lookup.</param>
public sealed class SearchCustomFieldReferencesQueryHandler(CustomFieldReferences references) : IRequestHandler<SearchCustomFieldReferencesQuery, IReadOnlyList<CustomFieldReferenceDto>>
{
    private const int DefaultLimit = 20;
    private const int MaxTerm = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomFieldReferenceDto>> Handle(SearchCustomFieldReferencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var term = request.Term ?? string.Empty;
        return references.SearchAsync(request.Target, term.Length > MaxTerm ? term[..MaxTerm] : term, request.Limit ?? DefaultLimit, cancellationToken);
    }
}
