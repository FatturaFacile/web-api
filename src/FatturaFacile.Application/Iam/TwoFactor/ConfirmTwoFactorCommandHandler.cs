// <copyright file="ConfirmTwoFactorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="ConfirmTwoFactorCommand"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmTwoFactorCommandHandler(
    ICurrentUserService currentUser,
    ITwoFactorGateway twoFactor,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<ConfirmTwoFactorCommand, RecoveryCodesDto>
{
    /// <summary>
    /// The error code of a confirmation without a pending enrolment or with a second factor already enabled.
    /// </summary>
    public const string NotPendingCode = "two_factor_not_pending";

    /// <inheritdoc/>
    public Task<RecoveryCodesDto> Handle(ConfirmTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Code!, cancellationToken);
    }

    private async Task<RecoveryCodesDto> HandleCoreAsync(string code, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
        if (state.Enabled || !state.SetupPending)
        {
            throw new BusinessRuleViolationException(NotPendingCode, "There is no pending two-factor setup to confirm.");
        }

        var codes = await twoFactor.ConfirmTotpAsync(userId, code, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("code", "The two-factor code is invalid.");
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorEnabled, SubjectUserId = userId, MfaMethod = TwoFactorStatusReader.TotpMethod }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RecoveryCodesDto(codes);
    }
}
