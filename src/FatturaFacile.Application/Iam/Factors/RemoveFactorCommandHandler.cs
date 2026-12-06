// <copyright file="RemoveFactorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Handles <see cref="RemoveFactorCommand"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="verifiers">The verifiers of the second factor methods.</param>
/// <param name="requirement">The tenant second factor requirement.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveFactorCommandHandler(
    ICurrentUserService currentUser,
    IFactorAccountGateway factors,
    IEnumerable<IFactorVerifier> verifiers,
    TwoFactorRequirement requirement,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveFactorCommand, FactorEnrolmentDto>
{
    /// <summary>The error code returned when the method is not enabled.</summary>
    public const string NotEnabledCode = "two_factor_method_not_enabled";

    /// <inheritdoc/>
    public Task<FactorEnrolmentDto> Handle(RemoveFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FactorEnrolmentDto> HandleCoreAsync(RemoveFactorCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var profile = await factors.FindAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        if (!profile.Has(request.Method))
        {
            throw new BusinessRuleViolationException(NotEnabledCode, "This second factor is not enabled.");
        }

        var others = profile.EnrolledMethods().Count(m => !string.Equals(m, request.Method, StringComparison.Ordinal));
        if (others == 0 && await requirement.IsRequiredAsync(userId, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException(DisableTwoFactorCommandHandler.RequiredCode, "The security policy of the tenant requires a second factor.");
        }

        var answer = new ChallengeAnswer(request.Code, request.RecoveryCode, request.EmailCode, request.SmsCode, PushRequestId: null);
        var verifier = verifiers.FirstOrDefault(v => string.Equals(v.Method, answer.Method, StringComparison.Ordinal));
        if (verifier is null || !await verifier.VerifyAsync(userId, answer.Secret, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The two-factor code is invalid.");
        }

        await factors.RemoveAsync(userId, request.Method, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorMethodDisabled, SubjectUserId = userId, MfaMethod = request.Method }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new FactorEnrolmentDto(request.Method, Enabled: false, Pending: false, Destination: null);
    }
}
