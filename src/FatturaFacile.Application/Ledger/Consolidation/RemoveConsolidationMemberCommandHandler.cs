// <copyright file="RemoveConsolidationMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="RemoveConsolidationMemberCommand"/>: the member goes with its group account mappings, its acquisitions and the
/// intercompany relations it takes part in.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="members">The member repository.</param>
/// <param name="accountMappings">The group account mapping repository.</param>
/// <param name="relations">The relation eraser.</param>
/// <param name="acquisitions">The acquisition eraser.</param>
public sealed class RemoveConsolidationMemberCommandHandler(
    ConsolidationGroupStore store,
    IRepository<ConsolidationMember> members,
    IRepository<ConsolidationAccountMapping> accountMappings,
    ConsolidationRelationEraser relations,
    ConsolidationAcquisitionEraser acquisitions)
    : IRequestHandler<RemoveConsolidationMemberCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RemoveConsolidationMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(RemoveConsolidationMemberCommand command, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        var member = await store.GetMemberAsync(group.Id, command.MemberId, cancellationToken).ConfigureAwait(false);
        foreach (var mapping in await accountMappings.ListAsync(m => m.GroupId == group.Id && m.MemberTenantId == member.MemberTenantId, cancellationToken).ConfigureAwait(false))
        {
            accountMappings.Remove(mapping);
        }

        await relations.RemoveOfMemberAsync(group.Id, member.MemberTenantId, cancellationToken).ConfigureAwait(false);
        await acquisitions.RemoveOfMemberAsync(group.Id, member.MemberTenantId, cancellationToken).ConfigureAwait(false);
        members.Remove(member);
        return true;
    }
}
