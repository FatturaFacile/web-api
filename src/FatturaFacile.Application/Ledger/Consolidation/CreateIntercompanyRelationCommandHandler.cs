// <copyright file="CreateIntercompanyRelationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="CreateIntercompanyRelationCommand"/>: a relation without account mappings.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="relations">The relation repository.</param>
public sealed class CreateIntercompanyRelationCommandHandler(ConsolidationGroupStore store, IRepository<IntercompanyRelation> relations)
    : IRequestHandler<CreateIntercompanyRelationCommand, IntercompanyRelationDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyRelationDto> Handle(CreateIntercompanyRelationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyRelationDto> HandleCoreAsync(CreateIntercompanyRelationCommand command, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        var relation = new IntercompanyRelation(group.Id, command.EntityATenantId!.Value, command.EntityBTenantId!.Value);
        relation.Describe(command.ToleranceAmount ?? IntercompanyRelation.DefaultTolerance, command.Currency, command.Description);
        await relations.AddAsync(relation, cancellationToken).ConfigureAwait(false);
        return IntercompanyRelationDto.From(relation, []);
    }
}
