// <copyright file="GetMemberCardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="GetMemberCardQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="credentialService">The credential service.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetMemberCardQueryHandler(
    AssociationAreaTokenService areaTokens,
    AssociationCredentialService credentialService,
    IRepository<AssociationMembership> memberships,
    TimeProvider timeProvider)
    : IRequestHandler<GetMemberCardQuery, MemberCardDto>
{
    /// <inheritdoc/>
    public Task<MemberCardDto> Handle(GetMemberCardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberCardDto> HandleCoreAsync(GetMemberCardQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var member = access.Subject(request.MemberId);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var memberMemberships = await memberships.ListAsync(m => m.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var current = memberMemberships
            .Where(m => m.IsCurrentOn(today))
            .OrderByDescending(m => m.ValidTo)
            .FirstOrDefault();

        var credential = await credentialService.GetCurrentQrAsync(member.Id, cancellationToken).ConfigureAwait(false);
        var qrPayload = current is null || credential is null ? null : credentialService.BuildQrPayload(credential);

        return new MemberCardDto(
            current?.Id,
            current?.CardNumber,
            current?.Status,
            current?.ValidTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            qrPayload);
    }
}
