// <copyright file="SaveConsolidationMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="SaveConsolidationMemberCommand"/>: the company of the group owner is the parent of the group; the terms of a
/// member are replaced as a whole.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="members">The member repository.</param>
/// <param name="directory">The tenant directory.</param>
/// <param name="unitOfWork">The unit of work, saved before the group is read back with its new member.</param>
public sealed class SaveConsolidationMemberCommandHandler(
    ConsolidationGroupStore store,
    IRepository<ConsolidationMember> members,
    ConsolidationTenantDirectory directory,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveConsolidationMemberCommand, ConsolidationGroupDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationGroupDto> Handle(SaveConsolidationMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationGroupDto> HandleCoreAsync(SaveConsolidationMemberCommand command, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        ConsolidationMember member;
        if (command.MemberId is { } memberId)
        {
            member = await store.GetMemberAsync(group.Id, memberId, cancellationToken).ConfigureAwait(false);
            members.Update(member);
        }
        else
        {
            var tenantId = command.MemberTenantId!.Value;
            member = new ConsolidationMember(group.Id, tenantId, command.OwnershipPercentage!.Value, command.ConsolidationMethod!);
            member.MarkParent(tenantId == directory.ActiveTenantId);
            await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        }

        member.Reconfigure(
            command.OwnershipPercentage!.Value,
            command.ConsolidationMethod!,
            command.HolderTenantId,
            command.FiscalYearOffsetMonths ?? 0,
            command.ConsolidationBasis ?? ConsolidationVocabulary.BasisOwnYear,
            command.TaxRate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(group, withRelations: false, cancellationToken).ConfigureAwait(false);
    }
}
