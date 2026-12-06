// <copyright file="RenamePasskeyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="RenamePasskeyCommand"/>.
/// </summary>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="credentials">The credential repository.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenamePasskeyCommandHandler(
    ICurrentUserService currentUser,
    IRepository<WebAuthnCredential> credentials,
    IMapper mapper,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RenamePasskeyCommand, PasskeyDto>
{
    /// <inheritdoc/>
    public Task<PasskeyDto> Handle(RenamePasskeyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PasskeyDto> HandleCoreAsync(RenamePasskeyCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var credential = await credentials.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (credential is null || credential.UserId != userId || credential.IsRevoked)
        {
            throw EntityNotFoundException.For(nameof(WebAuthnCredential), request.Id);
        }

        credential.Rename(request.Name!);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PasskeyRenamed, SubjectUserId = userId, MfaMethod = "webauthn" }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PasskeyDto>(credential);
    }
}
