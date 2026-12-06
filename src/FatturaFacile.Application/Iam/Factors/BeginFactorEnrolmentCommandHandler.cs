// <copyright file="BeginFactorEnrolmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Handles <see cref="BeginFactorEnrolmentCommand"/>.
/// </summary>
/// <param name="confirmation">The password confirmation guard.</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="dispatcher">The code dispatcher.</param>
public sealed class BeginFactorEnrolmentCommandHandler(PasswordConfirmationGuard confirmation, IFactorAccountGateway factors, FactorCodeDispatcher dispatcher)
    : IRequestHandler<BeginFactorEnrolmentCommand, FactorEnrolmentDto>
{
    /// <summary>The error code returned when the method is already confirmed.</summary>
    public const string AlreadyEnabledCode = "two_factor_method_already_enabled";

    /// <inheritdoc/>
    public Task<FactorEnrolmentDto> Handle(BeginFactorEnrolmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FactorEnrolmentDto> HandleCoreAsync(BeginFactorEnrolmentCommand request, CancellationToken cancellationToken)
    {
        var userId = await confirmation.RequireAsync(request.CurrentPassword, cancellationToken).ConfigureAwait(false);
        var profile = await factors.FindAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        if (profile.Has(request.Method))
        {
            throw new BusinessRuleViolationException(AlreadyEnabledCode, "This second factor is already enabled.");
        }

        var phone = string.Equals(request.Method, FactorMethods.Sms, StringComparison.Ordinal) ? request.Phone!.Trim() : null;
        if (phone is not null)
        {
            await factors.StartSmsEnrolmentAsync(userId, phone, cancellationToken).ConfigureAwait(false);
        }

        await dispatcher.SendAsync(profile, request.Method, phone, cancellationToken).ConfigureAwait(false);
        var destination = phone is null ? FactorDestination.Of(profile, request.Method) : FactorDestination.MaskPhone(phone);
        return new FactorEnrolmentDto(request.Method, Enabled: false, Pending: true, destination);
    }
}
