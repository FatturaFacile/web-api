// <copyright file="GetCustomFieldDefinitionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="GetCustomFieldDefinitionQuery"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCustomFieldDefinitionQueryHandler(ICustomFieldDefinitionStore store, IMapper mapper) : IRequestHandler<GetCustomFieldDefinitionQuery, CustomFieldDefinitionDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldDefinitionDto> Handle(GetCustomFieldDefinitionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldDefinitionDto> HandleCoreAsync(GetCustomFieldDefinitionQuery request, CancellationToken cancellationToken)
    {
        var definition = await store.FindAsync(request.Id, withArchived: true, cancellationToken).ConfigureAwait(false)
            ?? throw CustomFieldErrors.DefinitionNotFound();
        return mapper.Map<CustomFieldDefinitionDto>(definition);
    }
}
