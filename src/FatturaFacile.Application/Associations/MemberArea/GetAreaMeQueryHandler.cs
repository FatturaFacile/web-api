// <copyright file="GetAreaMeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="GetAreaMeQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetAreaMeQueryHandler(
    AssociationAreaTokenService areaTokens,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<GetAreaMeQuery, AreaMeDto>
{
    /// <inheritdoc/>
    public Task<AreaMeDto> Handle(GetAreaMeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AreaMeDto> HandleCoreAsync(GetAreaMeQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        var contactSummary = new AreaContactSummaryDto(
            access.Contact.FirstName,
            access.Contact.LastName,
            access.Contact.Email,
            access.Contact.Phone);

        var profile = access.Self is null
            ? null
            : AreaMemberDto.FromEntity(access.Self, access.Contact, today, protector);

        var wards = access.Wards
            .Select(w => AreaMemberDto.FromEntity(w, access.WardContacts.GetValueOrDefault(w.Id), today, protector))
            .ToList();

        return new AreaMeDto(access.Roles(), contactSummary, profile, wards);
    }
}
