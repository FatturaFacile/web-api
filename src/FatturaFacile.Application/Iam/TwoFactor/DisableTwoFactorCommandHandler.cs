// <copyright file="DisableTwoFactorCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="DisableTwoFactorCommand"/>: refused while the tenant policy requires a second factor (403).
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="requirement">The policy requirement.</param>
/// <param name="reader">The status reader.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DisableTwoFactorCommandHandler(
    ICurrentUserService currentUser,
    ITwoFactorGateway twoFactor,
    TwoFactorRequirement requirement,
    TwoFactorStatusReader reader,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<DisableTwoFactorCommand, TwoFactorStatusDto>
{
    /// <summary>
    /// The error code of a second factor disabled while the policy requires it.
    /// </summary>
    public const string RequiredCode = "two_factor_required";

    /// <summary>
    /// The error code of a second factor disabled while none is enabled.
    /// </summary>
    public const string NotEnabledCode = "two_factor_not_enabled";

    /// <inheritdoc/>
    public Task<TwoFactorStatusDto> Handle(DisableTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TwoFactorStatusDto> HandleCoreAsync(DisableTwoFactorCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
        if (!state.Enabled)
        {
            throw new BusinessRuleViolationException(NotEnabledCode, "No second factor is enabled.");
        }

        if (await requirement.IsRequiredAsync(userId, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException(RequiredCode, "The security policy of the tenant requires a second factor.");
        }

        if (!await twoFactor.VerifyAsync(userId, request.Code, request.RecoveryCode, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The two-factor code is invalid.");
        }

        await twoFactor.DisableAsync(userId, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorDisabled, SubjectUserId = userId, MfaMethod = TwoFactorStatusReader.TotpMethod }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(userId, cancellationToken).ConfigureAwait(false);
    }
}
