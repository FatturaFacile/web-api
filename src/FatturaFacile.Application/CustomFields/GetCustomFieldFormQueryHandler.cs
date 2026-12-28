// <copyright file="GetCustomFieldFormQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="GetCustomFieldFormQuery"/>.</summary>
/// <param name="layouts">The layouts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCustomFieldFormQueryHandler(CustomFieldLayouts layouts, IMapper mapper) : IRequestHandler<GetCustomFieldFormQuery, CustomFieldFormDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldFormDto> Handle(GetCustomFieldFormQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldFormDto> HandleCoreAsync(GetCustomFieldFormQuery request, CancellationToken cancellationToken)
    {
        if (!CustomFieldEntities.IsKnown(request.Entity))
        {
            throw CustomFieldErrors.EntityNotFound();
        }

        var active = await layouts.ActiveAsync(request.Entity, cancellationToken).ConfigureAwait(false);
        var layout = await layouts.LayoutAsync(request.Entity, active, cancellationToken).ConfigureAwait(false);
        return new CustomFieldFormDto(request.Entity, CustomFieldEntities.StandardFields(request.Entity), mapper.Map<List<CustomFieldDefinitionDto>>(active), layout);
    }
}
