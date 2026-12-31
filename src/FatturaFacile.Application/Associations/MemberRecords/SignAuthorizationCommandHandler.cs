// <copyright file="SignAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="SignAuthorizationCommand"/>.</summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignAuthorizationCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationAuthorization> authorizations,
    IRepository<AssociationGuardianship> guardianships,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SignAuthorizationCommand, AreaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<AreaAuthorizationDto> Handle(SignAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AreaAuthorizationDto> HandleCoreAsync(SignAuthorizationCommand request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        var memberId = access.Subject(request.MemberId).Id;
        if (!access.IsGuardianOf(memberId))
        {
            throw AssociationErrors.NotFound("Member not found.");
        }

        var authorization = await authorizations.GetByIdAsync(request.AuthorizationId, cancellationToken).ConfigureAwait(false);
        if (authorization?.MinorMemberId != memberId)
        {
            throw AssociationErrors.NotFound("Authorization not found.");
        }

        if (!string.Equals(authorization.Status, "pending", StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.authorization_not_pending", "This authorization is not pending.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var contactId = access.Contact.Id;
        var links = await guardianships.ListAsync(g => g.MinorMemberId == memberId && g.GuardianContactId == contactId, cancellationToken).ConfigureAwait(false);
        var guardianship = links.FirstOrDefault(g => g.IsActiveOn(today))
            ?? throw AssociationErrors.NotFound("Guardianship not found.");

        authorization.Status = "signed";
        authorization.GuardianshipId = guardianship.Id;
        authorization.SignedAt = now;
        authorization.SignedNameProtected = protector.Protect(request.SignedName.Trim());
        authorization.SignedIp = request.IpAddress;
        authorization.SignedUserAgent = request.UserAgent is { Length: > 500 } ? request.UserAgent[..500] : request.UserAgent;
        authorization.SignedWithTokenId = access.Token.Id;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new AreaAuthorizationDto(
            authorization.Id,
            authorization.MinorMemberId,
            authorization.Title,
            authorization.Body,
            authorization.Status,
            authorization.ValidUntil,
            authorization.SignedAt,
            protector.Reveal(authorization.SignedNameProtected),
            authorization.RevokedAt);
    }
}
