// <copyright file="RegenerateRecoveryCodesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="RegenerateRecoveryCodesCommand"/>.
/// </summary>
/// <param name="confirmation">The password confirmation guard.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegenerateRecoveryCodesCommandHandler(
    PasswordConfirmationGuard confirmation,
    ITwoFactorGateway twoFactor,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RegenerateRecoveryCodesCommand, RecoveryCodesDto>
{
    /// <inheritdoc/>
    public Task<RecoveryCodesDto> Handle(RegenerateRecoveryCodesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecoveryCodesDto> HandleCoreAsync(RegenerateRecoveryCodesCommand request, CancellationToken cancellationToken)
    {
        var userId = await confirmation.RequireAsync(request.CurrentPassword, cancellationToken).ConfigureAwait(false);
        var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
        if (!state.Enabled)
        {
            throw new BusinessRuleViolationException(DisableTwoFactorCommandHandler.NotEnabledCode, "No second factor is enabled.");
        }

        var codes = await twoFactor.RegenerateRecoveryCodesAsync(userId, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.RecoveryCodesRegenerated, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RecoveryCodesDto(codes);
    }
}
