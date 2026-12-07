// <copyright file="DeleteConsolidationGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteConsolidationGroupCommand"/>: the group goes with its members, relations, account mappings, acquisitions,
/// runs, dividends and transactions. A group that has a locked run is refused with 409.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="groups">The group repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="accountMappings">The group account mapping repository.</param>
/// <param name="relations">The relation eraser.</param>
/// <param name="acquisitions">The acquisition eraser.</param>
/// <param name="runs">The run eraser.</param>
/// <param name="dividends">The intragroup dividend repository.</param>
/// <param name="transactions">The intragroup transaction repository.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The tables that go with a group, removed by hand because the soft delete does not cascade.")]
public sealed class DeleteConsolidationGroupCommandHandler(
    ConsolidationGroupStore store,
    IRepository<ConsolidationGroup> groups,
    IRepository<ConsolidationMember> members,
    IRepository<ConsolidationAccountMapping> accountMappings,
    ConsolidationRelationEraser relations,
    ConsolidationAcquisitionEraser acquisitions,
    ConsolidationRunEraser runs,
    IRepository<IntragroupDividend> dividends,
    IRepository<IntragroupTransaction> transactions)
    : IRequestHandler<DeleteConsolidationGroupCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteConsolidationGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteConsolidationGroupCommand command, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (await runs.HasLockedRunAsync(group.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ConsolidationErrors.LockedRunInGroup();
        }

        foreach (var member in await members.ListAsync(m => m.GroupId == group.Id, cancellationToken).ConfigureAwait(false))
        {
            members.Remove(member);
        }

        foreach (var mapping in await accountMappings.ListAsync(m => m.GroupId == group.Id, cancellationToken).ConfigureAwait(false))
        {
            accountMappings.Remove(mapping);
        }

        await relations.RemoveOfGroupAsync(group.Id, cancellationToken).ConfigureAwait(false);
        await acquisitions.RemoveOfGroupAsync(group.Id, cancellationToken).ConfigureAwait(false);
        await runs.RemoveOfGroupAsync(group.Id, cancellationToken).ConfigureAwait(false);
        foreach (var dividend in await dividends.ListAsync(d => d.GroupId == group.Id, cancellationToken).ConfigureAwait(false))
        {
            dividends.Remove(dividend);
        }

        foreach (var transaction in await transactions.ListAsync(t => t.GroupId == group.Id, cancellationToken).ConfigureAwait(false))
        {
            transactions.Remove(transaction);
        }

        groups.Remove(group);
        return true;
    }
}
