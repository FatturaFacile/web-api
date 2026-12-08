// <copyright file="ListItalianVatSectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Handles <see cref="ListItalianVatSectionsQuery"/>; the standard sectionals are created on first use.
/// </summary>
/// <param name="provider">The sectional provider.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListItalianVatSectionsQueryHandler(ItalianVatSectionProvider provider, IMapper mapper)
    : IRequestHandler<ListItalianVatSectionsQuery, IReadOnlyList<ItalianVatSectionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatSectionDto>> Handle(ListItalianVatSectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatSectionDto>> HandleCoreAsync(ListItalianVatSectionsQuery query, CancellationToken cancellationToken)
    {
        var sections = await provider.ListAsync(query.RegisterType, cancellationToken).ConfigureAwait(false);
        return [.. sections.Select(mapper.Map<ItalianVatSectionDto>)];
    }
}
