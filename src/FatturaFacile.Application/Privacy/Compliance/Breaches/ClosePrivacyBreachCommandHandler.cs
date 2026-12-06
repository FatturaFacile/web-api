// <copyright file="ClosePrivacyBreachCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="ClosePrivacyBreachCommand"/>.
/// </summary>
/// <param name="breaches">The breach operator.</param>
public sealed class ClosePrivacyBreachCommandHandler(PrivacyBreachOperator breaches)
    : IRequestHandler<ClosePrivacyBreachCommand, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(ClosePrivacyBreachCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return breaches.ApplyAsync(request.Id, (breach, now) => breach.Close(now), cancellationToken);
    }
}
