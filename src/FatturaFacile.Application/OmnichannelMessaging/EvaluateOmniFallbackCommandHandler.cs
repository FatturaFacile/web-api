// <copyright file="EvaluateOmniFallbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="EvaluateOmniFallbackCommand"/>.</summary>
/// <param name="fallback">The SMS fallback.</param>
public sealed class EvaluateOmniFallbackCommandHandler(OmniFallback fallback) : IRequestHandler<EvaluateOmniFallbackCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(EvaluateOmniFallbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.MessageId, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid messageId, CancellationToken cancellationToken) =>
        await fallback.EvaluateAsync(messageId, publicBase: null, cancellationToken).ConfigureAwait(false) is not null;
}
