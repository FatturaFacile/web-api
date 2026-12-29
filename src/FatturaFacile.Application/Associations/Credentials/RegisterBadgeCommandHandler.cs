// <copyright file="RegisterBadgeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Handles <see cref="RegisterBadgeCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="credentials">The credentials.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterBadgeCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationCredential> credentials,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterBadgeCommand, CredentialDto>
{
    /// <inheritdoc/>
    public Task<CredentialDto> Handle(RegisterBadgeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CredentialDto> HandleCoreAsync(RegisterBadgeCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var hash = AssociationCredentialService.BadgeHash(request.Uid!, member.TenantId!.Value);
        var known = await credentials.ListAsync(c => c.LookupHash == hash, cancellationToken).ConfigureAwait(false);
        if (known.Any(c => c.RevokedAt is null))
        {
            throw AssociationErrors.Conflict("associations.badge_already_registered", "This badge is already registered.");
        }

        // The hash is unique: a revoked badge handed out again gives its hash to the new registration.
        foreach (var revoked in known)
        {
            var tracked = await credentials.GetByIdAsync(revoked.Id, cancellationToken).ConfigureAwait(false);
            tracked?.LookupHash = null;
        }

        var credential = new AssociationCredential
        {
            MemberId = member.Id,
            Kind = AssociationCredential.BadgeKind,
            LookupHash = hash,
            ExpiresAt = request.ExpiresAt?.UtcDateTime,
        };
        await credentials.AddAsync(credential, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CredentialDto(credential.Id, credential.MemberId, credential.Kind, credential.ExpiresAt, credential.CreatedAt);
    }
}
