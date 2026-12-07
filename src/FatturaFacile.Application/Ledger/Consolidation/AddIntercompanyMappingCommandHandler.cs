// <copyright file="AddIntercompanyMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="AddIntercompanyMappingCommand"/>: the relation is returned with all its account mappings.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="mappings">The account mapping repository.</param>
/// <param name="unitOfWork">The unit of work, saved before the relation is read back with its new mapping.</param>
public sealed class AddIntercompanyMappingCommandHandler(ConsolidationGroupStore store, IRepository<IntercompanyAccountMapping> mappings, IUnitOfWork unitOfWork)
    : IRequestHandler<AddIntercompanyMappingCommand, IntercompanyRelationDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyRelationDto> Handle(AddIntercompanyMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyRelationDto> HandleCoreAsync(AddIntercompanyMappingCommand command, CancellationToken cancellationToken)
    {
        var relation = await store.GetRelationAsync(command.RelationId, cancellationToken).ConfigureAwait(false);
        await mappings.AddAsync(new IntercompanyAccountMapping(relation.Id, command.MappingType!, command.AccountAId!.Value, command.AccountBId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentRelationAsync(relation, cancellationToken).ConfigureAwait(false);
    }
}
