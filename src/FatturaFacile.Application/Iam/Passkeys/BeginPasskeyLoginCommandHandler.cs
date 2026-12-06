// <copyright file="BeginPasskeyLoginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="BeginPasskeyLoginCommand"/>.
/// </summary>
/// <param name="passkeys">The WebAuthn service.</param>
public sealed class BeginPasskeyLoginCommandHandler(IPasskeyService passkeys) : IRequestHandler<BeginPasskeyLoginCommand, PasskeyChallenge>
{
    /// <inheritdoc/>
    public Task<PasskeyChallenge> Handle(BeginPasskeyLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return passkeys.BeginLoginAsync(cancellationToken);
    }
}
