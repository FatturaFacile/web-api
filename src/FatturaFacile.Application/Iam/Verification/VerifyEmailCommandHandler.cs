// <copyright file="VerifyEmailCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Handles <see cref="VerifyEmailCommand"/>: an unknown or used token is a 400, an expired one a 410.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyEmailCommandHandler(
    IRepository<EmailVerificationToken> tokens,
    IAccountGateway accounts,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<VerifyEmailCommand, bool>
{
    /// <summary>
    /// The error code of an unknown or already used token.
    /// </summary>
    public const string InvalidCode = "verification_token_invalid";

    /// <summary>
    /// The error code of an expired token.
    /// </summary>
    public const string ExpiredCode = "verification_token_expired";

    /// <inheritdoc/>
    public Task<bool> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Token!, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(string token, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(token);
        var rows = await tokens.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 || rows[0].IsUsed())
        {
            throw new BadRequestException(InvalidCode, "The verification link is not valid.");
        }

        var found = rows[0];

        var now = clock.UtcNow;
        if (found.IsExpired(now))
        {
            throw new GoneException(ExpiredCode, "The verification link has expired.");
        }

        var account = await accounts.FindByIdAsync(found.UserId, cancellationToken).ConfigureAwait(false)
            ?? throw new BadRequestException(InvalidCode, "The verification link is not valid.");
        await accounts.ConfirmEmailAsync(account.Id, cancellationToken).ConfigureAwait(false);
        found.MarkUsed(now);
        tokens.Update(found);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.EmailVerified, SubjectUserId = account.Id, TenantId = account.PreferredTenantId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
