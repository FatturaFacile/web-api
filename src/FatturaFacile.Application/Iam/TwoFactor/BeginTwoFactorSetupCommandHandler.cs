// <copyright file="BeginTwoFactorSetupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="BeginTwoFactorSetupCommand"/>: refuses when an authenticator is already active (422).
/// </summary>
/// <param name="confirmation">The password confirmation guard.</param>
/// <param name="twoFactor">The second factor gateway.</param>
public sealed class BeginTwoFactorSetupCommandHandler(PasswordConfirmationGuard confirmation, ITwoFactorGateway twoFactor)
    : IRequestHandler<BeginTwoFactorSetupCommand, TwoFactorSetupDto>
{
    /// <summary>
    /// The error code of an enrolment attempted while a second factor is enabled.
    /// </summary>
    public const string AlreadyEnabledCode = "two_factor_already_enabled";

    /// <inheritdoc/>
    public Task<TwoFactorSetupDto> Handle(BeginTwoFactorSetupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TwoFactorSetupDto> HandleCoreAsync(BeginTwoFactorSetupCommand request, CancellationToken cancellationToken)
    {
        var userId = await confirmation.RequireAsync(request.CurrentPassword, cancellationToken).ConfigureAwait(false);
        var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
        if (state.Enabled)
        {
            throw new BusinessRuleViolationException(AlreadyEnabledCode, "A second factor is already enabled.");
        }

        var setup = await twoFactor.BeginTotpSetupAsync(userId, cancellationToken).ConfigureAwait(false);
        return new TwoFactorSetupDto(setup.Secret, setup.OtpAuthUri);
    }
}
