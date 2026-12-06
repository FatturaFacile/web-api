// <copyright file="ConfirmFactorEnrolmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Handles <see cref="ConfirmFactorEnrolmentCommand"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="codes">The one-time code store.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmFactorEnrolmentCommandHandler(
    ICurrentUserService currentUser,
    IFactorAccountGateway factors,
    IOneTimeCodeStore codes,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<ConfirmFactorEnrolmentCommand, FactorEnrolmentDto>
{
    /// <inheritdoc/>
    public Task<FactorEnrolmentDto> Handle(ConfirmFactorEnrolmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FactorEnrolmentDto> HandleCoreAsync(ConfirmFactorEnrolmentCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var profile = await factors.FindAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        if (profile.Has(request.Method))
        {
            throw new BusinessRuleViolationException(BeginFactorEnrolmentCommandHandler.AlreadyEnabledCode, "This second factor is already enabled.");
        }

        var isSms = string.Equals(request.Method, FactorMethods.Sms, StringComparison.Ordinal);
        if (isSms && profile.SmsPhone is null)
        {
            throw new BusinessRuleViolationException(SendFactorCodeCommandHandler.NotConfiguredCode, "The second factor was not configured.");
        }

        if (!await codes.ConsumeAsync(userId, request.Method, request.Code!, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The code is invalid or has expired.");
        }

        await factors.ConfirmAsync(userId, request.Method, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorMethodEnabled, SubjectUserId = userId, MfaMethod = request.Method }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new FactorEnrolmentDto(request.Method, Enabled: true, Pending: false, FactorDestination.Of(profile, request.Method));
    }
}
