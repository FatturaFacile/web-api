// <copyright file="DownloadMembershipCardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="DownloadMembershipCardQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="membershipTypes">The types.</param>
/// <param name="years">The years.</param>
/// <param name="credentials">The QR codes.</param>
public sealed class DownloadMembershipCardQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationYear> years,
    AssociationCredentialService credentials)
    : IRequestHandler<DownloadMembershipCardQuery, MemberCardPdfDto>
{
    /// <inheritdoc/>
    public Task<MemberCardPdfDto> Handle(DownloadMembershipCardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberCardPdfDto> HandleCoreAsync(DownloadMembershipCardQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var membership = await memberships.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Membership not found.");
        if (string.IsNullOrWhiteSpace(membership.CardNumber))
        {
            throw AssociationErrors.RuleViolation("associations.card_not_issued", "No membership card has been issued yet.");
        }

        var member = await members.GetByIdAsync(membership.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var contact = await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false);
        var type = await membershipTypes.GetByIdAsync(membership.MembershipTypeId, cancellationToken).ConfigureAwait(false);
        var year = await years.GetByIdAsync(membership.YearId, cancellationToken).ConfigureAwait(false);
        var credential = await credentials.GetCurrentQrAsync(member.Id, cancellationToken).ConfigureAwait(false);
        var bytes = AssociationCardDocument.Render(
            contact?.DisplayName ?? member.Id.ToString("D"),
            membership,
            type?.Name,
            year?.Name,
            credential is null ? null : credentials.BuildQrPayload(credential));
        return new MemberCardPdfDto(bytes, $"card-{membership.CardNumber}.pdf");
    }
}
