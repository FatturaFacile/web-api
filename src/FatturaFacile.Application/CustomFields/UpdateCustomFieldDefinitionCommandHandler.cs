// <copyright file="UpdateCustomFieldDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="UpdateCustomFieldDefinitionCommand"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="texts">The texts.</param>
public sealed class UpdateCustomFieldDefinitionCommandHandler(ICustomFieldDefinitionStore store, IUnitOfWork unitOfWork, IMapper mapper, CustomFieldTexts texts) : IRequestHandler<UpdateCustomFieldDefinitionCommand, CustomFieldDefinitionDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldDefinitionDto> Handle(UpdateCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldDefinitionDto> HandleCoreAsync(UpdateCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await store.FindAsync(request.Id, withArchived: false, cancellationToken).ConfigureAwait(false)
            ?? throw CustomFieldErrors.DefinitionNotFound();
        var existing = await store.ListAsync(definition.EntityType, withArchived: true, cancellationToken).ConfigureAwait(false);
        CustomFieldDefinitionChanges.Apply(definition, request.Input);
        var problems = DefinitionConfigValidator.Validate(definition, request.Input.VisibilityRule.Value, request.Input.RequiredRule.Value, existing);
        if (problems.Count > 0)
        {
            unitOfWork.DiscardChanges();
            throw await texts.RejectionAsync(problems, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomFieldDefinitionDto>(definition);
    }
}
