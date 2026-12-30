// <copyright file="ListCustomFieldDefinitionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="ListCustomFieldDefinitionsQuery"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomFieldDefinitionsQueryHandler(ICustomFieldDefinitionStore store, IMapper mapper) : IRequestHandler<ListCustomFieldDefinitionsQuery, IReadOnlyList<CustomFieldDefinitionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomFieldDefinitionDto>> Handle(ListCustomFieldDefinitionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CustomFieldDefinitionDto>> HandleCoreAsync(ListCustomFieldDefinitionsQuery request, CancellationToken cancellationToken)
    {
        var entity = CustomFieldEntities.IsKnown(request.EntityType) ? request.EntityType : null;
        var rows = await store.ListAsync(entity, request.WithArchived, cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<CustomFieldDefinitionDto>>(rows);
    }
}
