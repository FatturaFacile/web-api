// <copyright file="GetCustomFieldLayoutQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="GetCustomFieldLayoutQuery"/>.</summary>
/// <param name="layouts">The layouts.</param>
public sealed class GetCustomFieldLayoutQueryHandler(CustomFieldLayouts layouts) : IRequestHandler<GetCustomFieldLayoutQuery, CustomFieldLayoutViewDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldLayoutViewDto> Handle(GetCustomFieldLayoutQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldLayoutViewDto> HandleCoreAsync(GetCustomFieldLayoutQuery request, CancellationToken cancellationToken)
    {
        if (!CustomFieldEntities.IsKnown(request.Entity))
        {
            throw CustomFieldErrors.EntityNotFound();
        }

        var active = await layouts.ActiveAsync(request.Entity, cancellationToken).ConfigureAwait(false);
        return new CustomFieldLayoutViewDto(request.Entity, await layouts.LayoutAsync(request.Entity, active, cancellationToken).ConfigureAwait(false));
    }
}
