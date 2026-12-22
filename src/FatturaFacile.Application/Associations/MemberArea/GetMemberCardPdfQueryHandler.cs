// <copyright file="GetMemberCardPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="GetMemberCardPdfQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="credentialService">The credential service.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="membershipTypes">The membership type repository.</param>
/// <param name="years">The associative year repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetMemberCardPdfQueryHandler(
    AssociationAreaTokenService areaTokens,
    AssociationCredentialService credentialService,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationYear> years,
    IRepository<Contact> contacts,
    TimeProvider timeProvider)
    : IRequestHandler<GetMemberCardPdfQuery, MemberCardPdfDto>
{
    /// <inheritdoc/>
    public Task<MemberCardPdfDto> Handle(GetMemberCardPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberCardPdfDto> HandleCoreAsync(GetMemberCardPdfQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var member = access.Subject(request.MemberId);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var memberMemberships = await memberships.ListAsync(m => m.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var membership = memberMemberships
            .Where(m => m.IsCurrentOn(today))
            .OrderByDescending(m => m.ValidTo)
            .FirstOrDefault()
            ?? throw AssociationErrors.NotFound("Active membership not found.");

        if (string.IsNullOrWhiteSpace(membership.CardNumber))
        {
            throw AssociationErrors.RuleViolation("associations.card_not_issued", "No membership card has been issued yet.");
        }

        var contact = access.Self?.Id == member.Id
            ? access.Contact
            : access.WardContacts.GetValueOrDefault(member.Id)
                ?? await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false);

        var membershipType = await membershipTypes.GetByIdAsync(membership.MembershipTypeId, cancellationToken).ConfigureAwait(false);
        var year = await years.GetByIdAsync(membership.YearId, cancellationToken).ConfigureAwait(false);
        var credential = await credentialService.GetCurrentQrAsync(member.Id, cancellationToken).ConfigureAwait(false);
        var qrPayload = credential is null ? "N/A" : credentialService.BuildQrPayload(credential);

        var memberName = contact?.DisplayName ?? member.Id.ToString("D");
        List<string> lines =
        [
            $"Member: {memberName}",
            $"Card Number: {membership.CardNumber}",
            $"Type: {membershipType?.Name ?? "Standard"}",
            $"Year: {year?.Name ?? membership.ValidFrom.Year.ToString(CultureInfo.InvariantCulture)}",
            $"Valid From: {membership.ValidFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}",
            $"Valid To: {membership.ValidTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}",
            $"Status: {membership.Status}",
            $"QR Payload: {qrPayload}",
        ];

        var bytes = SimplePdfWriter.Write("Membership Card", lines);
        var safeFileName = $"card-{membership.CardNumber}.pdf";
        return new MemberCardPdfDto(bytes, safeFileName);
    }
}
