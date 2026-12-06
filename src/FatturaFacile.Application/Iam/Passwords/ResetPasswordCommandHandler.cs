// <copyright file="ResetPasswordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="ResetPasswordCommand"/>: redeems the token, applies the password policy and replaces the
/// password; every other sign-in of the account stops working because the security stamp rotates.
/// </summary>
/// <param name="guard">The reset token guard.</param>
/// <param name="passwords">The password policy guard.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResetPasswordCommandHandler(
    PasswordResetTokenGuard guard,
    PasswordAcceptanceGuard passwords,
    IAccountGateway accounts,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<ResetPasswordCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var token = await guard.RequireUsableAsync(request.Token!, cancellationToken).ConfigureAwait(false);
        var account = await accounts.FindByIdAsync(token.UserId, cancellationToken).ConfigureAwait(false);
        if (account is not { IsActive: true })
        {
            throw new BadRequestException(PasswordResetTokenGuard.InvalidCode, "The password reset link is not valid.");
        }

        var policy = await passwords.PolicyOfAsync(account, cancellationToken).ConfigureAwait(false);
        await passwords.EnsureAcceptableAsync(account, request.Password!, policy, cancellationToken).ConfigureAwait(false);
        var result = await accounts.SetPasswordAsync(account.Id, request.Password!, viaReset: true, policy.PasswordHistoryCount, cancellationToken).ConfigureAwait(false);
        if (!result.Succeeded)
        {
            throw RequestValidationException.ForField("password", result.Errors.Count > 0 ? result.Errors[0] : "The password is not valid.");
        }

        guard.Consume(token);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.PasswordReset, SubjectUserId = account.Id, TenantId = account.PreferredTenantId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
