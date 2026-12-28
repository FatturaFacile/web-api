// <copyright file="CreateCustomFieldDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="CreateCustomFieldDefinitionCommand"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="definitions">The repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="texts">The texts.</param>
public sealed class CreateCustomFieldDefinitionCommandHandler(ICustomFieldDefinitionStore store, IRepository<CustomFieldDefinition> definitions, IUnitOfWork unitOfWork, IMapper mapper, CustomFieldTexts texts) : IRequestHandler<CreateCustomFieldDefinitionCommand, CustomFieldDefinitionDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldDefinitionDto> Handle(CreateCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldDefinitionDto> HandleCoreAsync(CreateCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var entity = input.EntityType.Value!;
        var key = input.Key.Value!;
        var existing = await store.ListAsync(entity, withArchived: true, cancellationToken).ConfigureAwait(false);
        if (string.Equals(key, "custom", StringComparison.Ordinal)
            || CustomFieldEntities.StandardFields(entity).Contains(key, StringComparer.Ordinal)
            || existing.Any(d => string.Equals(d.Key, key, StringComparison.Ordinal)))
        {
            throw await texts.RejectionAsync([new CustomFieldProblem("key", "key_taken")], cancellationToken).ConfigureAwait(false);
        }

        var definition = new CustomFieldDefinition
        {
            EntityType = entity,
            Key = key,
            Type = input.Type.Value!,
            Position = existing.Count == 0 ? 1 : existing.Max(d => d.Position) + 1,
        };
        CustomFieldDefinitionChanges.Apply(definition, input);
        var problems = DefinitionConfigValidator.Validate(definition, input.VisibilityRule.Value, input.RequiredRule.Value, existing);
        if (problems.Count > 0)
        {
            throw await texts.RejectionAsync(problems, cancellationToken).ConfigureAwait(false);
        }

        await definitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomFieldDefinitionDto>(definition);
    }
}
