// <copyright file="SendChallengeCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Factors;
using MediatR;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Handles <see cref="SendChallengeCodeCommand"/>.
/// </summary>
/// <param name="resolver">The challenge resolver.</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="dispatcher">The code dispatcher.</param>
public sealed class SendChallengeCodeCommandHandler(ChallengeResolver resolver, IFactorAccountGateway factors, FactorCodeDispatcher dispatcher)
    : IRequestHandler<SendChallengeCodeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(SendChallengeCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(SendChallengeCodeCommand request, CancellationToken cancellationToken)
    {
        var resolved = await resolver.RequireAsync(request.ChallengeToken!, cancellationToken).ConfigureAwait(false);
        if (!resolved.Challenge.Methods.Contains(request.Method, StringComparer.Ordinal))
        {
            throw RequestValidationException.ForField("method", "The selected second factor method is not available for this sign-in.");
        }

        var profile = await factors.FindAsync(resolved.Challenge.UserId, cancellationToken).ConfigureAwait(false);
        if (profile is not { IsActive: true })
        {
            throw RequestValidationException.ForField("challenge_token", "The challenge is invalid or has expired. Sign in again.");
        }

        await dispatcher.SendAsync(profile, request.Method, phoneOverride: null, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
