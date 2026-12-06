// <copyright file="ChangePasswordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="ChangePasswordCommand"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="passwords">The password policy guard.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangePasswordCommandHandler(
    ICurrentUserService currentUser,
    IAccountGateway accounts,
    ITwoFactorGateway twoFactor,
    PasswordAcceptanceGuard passwords,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<ChangePasswordCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var account = await accounts.FindByIdAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        if (!await accounts.CheckPasswordAsync(userId, request.CurrentPassword!, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("current_password", "The current password is incorrect.");
        }

        if (account.TwoFactorEnabled
            && !await twoFactor.VerifyAsync(userId, request.Code, request.RecoveryCode, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The two-factor code is invalid.");
        }

        var policy = await passwords.PolicyOfAsync(account, cancellationToken).ConfigureAwait(false);
        await passwords.EnsureAcceptableAsync(account, request.Password!, policy, cancellationToken).ConfigureAwait(false);
        var result = await accounts.SetPasswordAsync(userId, request.Password!, viaReset: false, policy.PasswordHistoryCount, cancellationToken).ConfigureAwait(false);
        if (!result.Succeeded)
        {
            throw RequestValidationException.ForField("password", result.Errors.Count > 0 ? result.Errors[0] : "The password is not valid.");
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PasswordChanged, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
