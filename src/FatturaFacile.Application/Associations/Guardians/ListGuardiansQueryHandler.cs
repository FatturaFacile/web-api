// <copyright file="ListGuardiansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Handles <see cref="ListGuardiansQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="contacts">The contacts.</param>
public sealed class ListGuardiansQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationGuardianship> guardianships,
    IRepository<Contact> contacts)
    : IRequestHandler<ListGuardiansQuery, IReadOnlyList<GuardianshipDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GuardianshipDto>> Handle(ListGuardiansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GuardianshipDto>> HandleCoreAsync(ListGuardiansQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var links = await guardianships.ListAsync(g => g.MinorMemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var ids = links.Select(g => g.GuardianContactId).ToList();
        var cards = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return
        [
            .. links.OrderByDescending(g => g.IsPrimary).ThenBy(g => g.Id)
                .Select(g => GuardianshipMapping.ToDto(g, cards.GetValueOrDefault(g.GuardianContactId))),
        ];
    }
}
