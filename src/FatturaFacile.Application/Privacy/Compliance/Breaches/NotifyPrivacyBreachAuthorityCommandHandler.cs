// <copyright file="NotifyPrivacyBreachAuthorityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="NotifyPrivacyBreachAuthorityCommand"/>.
/// </summary>
/// <param name="breaches">The breach operator.</param>
public sealed class NotifyPrivacyBreachAuthorityCommandHandler(PrivacyBreachOperator breaches)
    : IRequestHandler<NotifyPrivacyBreachAuthorityCommand, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(NotifyPrivacyBreachAuthorityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return breaches.ApplyAsync(
            request.Id,
            (breach, now) => breach.NotifyAuthority(request.Regulation!, request.NotifiedAt ?? now, request.DelayReason),
            cancellationToken);
    }
}
