// <copyright file="RevokeCredentialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Handles <see cref="RevokeCredentialCommand"/>.</summary>
/// <param name="credentials">The credentials.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeCredentialCommandHandler(
    IRepository<AssociationCredential> credentials,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RevokeCredentialCommand>
{
    private const string StaffReason = "revoked by staff";

    /// <inheritdoc/>
    public Task Handle(RevokeCredentialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RevokeCredentialCommand request, CancellationToken cancellationToken)
    {
        var credential = await credentials.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Credential not found.");
        credential.RevokedAt = timeProvider.GetUtcNow().UtcDateTime;
        credential.RevokedReason = StaffReason;
        credentials.Update(credential);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
