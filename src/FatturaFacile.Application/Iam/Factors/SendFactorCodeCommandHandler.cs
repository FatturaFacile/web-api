// <copyright file="SendFactorCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Handles <see cref="SendFactorCodeCommand"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="dispatcher">The code dispatcher.</param>
public sealed class SendFactorCodeCommandHandler(ICurrentUserService currentUser, IFactorAccountGateway factors, FactorCodeDispatcher dispatcher)
    : IRequestHandler<SendFactorCodeCommand, FactorEnrolmentDto>
{
    /// <summary>The error code returned when the user never started the enrolment of the method.</summary>
    public const string NotConfiguredCode = "two_factor_method_not_configured";

    /// <inheritdoc/>
    public Task<FactorEnrolmentDto> Handle(SendFactorCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FactorEnrolmentDto> HandleCoreAsync(SendFactorCodeCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var profile = await factors.FindAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        var isEmail = string.Equals(request.Method, FactorMethods.Email, StringComparison.Ordinal);
        if (!isEmail && profile.SmsPhone is null)
        {
            throw new BusinessRuleViolationException(NotConfiguredCode, "The second factor was not configured.");
        }

        await dispatcher.SendAsync(profile, request.Method, phoneOverride: null, cancellationToken).ConfigureAwait(false);
        return new FactorEnrolmentDto(request.Method, profile.Has(request.Method), Pending: !profile.Has(request.Method), FactorDestination.Of(profile, request.Method));
    }
}
