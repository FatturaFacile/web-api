// <copyright file="RestoreCustomFieldDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="RestoreCustomFieldDefinitionCommand"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RestoreCustomFieldDefinitionCommandHandler(ICustomFieldDefinitionStore store, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<RestoreCustomFieldDefinitionCommand, CustomFieldDefinitionDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldDefinitionDto> Handle(RestoreCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldDefinitionDto> HandleCoreAsync(RestoreCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await store.FindAsync(request.Id, withArchived: true, cancellationToken).ConfigureAwait(false);
        if (definition is not { IsDeleted: true })
        {
            throw CustomFieldErrors.DefinitionNotFound();
        }

        definition.Restore();
        definition.IsActive = true;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomFieldDefinitionDto>(definition);
    }
}
