// <copyright file="RevokeAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Handles <see cref="RevokeAuthorizationCommand"/>.</summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeAuthorizationCommandHandler(
    IRepository<AssociationAuthorization> authorizations,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RevokeAuthorizationCommand, AreaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<AreaAuthorizationDto> Handle(RevokeAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AreaAuthorizationDto> HandleCoreAsync(RevokeAuthorizationCommand request, CancellationToken cancellationToken)
    {
        var row = await authorizations.GetByIdAsync(request.AuthorizationId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Authorization not found.");
        row.Status = "revoked";
        row.RevokedAt = timeProvider.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AreaAuthorizationDto(row.Id, row.MinorMemberId, row.Title, row.Body, row.Status, row.ValidUntil, row.SignedAt, protector.Reveal(row.SignedNameProtected), row.RevokedAt);
    }
}
