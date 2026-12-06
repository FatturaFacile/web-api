// <copyright file="NotifyPrivacyBreachSubjectsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="NotifyPrivacyBreachSubjectsCommand"/>.
/// </summary>
/// <param name="breaches">The breach operator.</param>
public sealed class NotifyPrivacyBreachSubjectsCommandHandler(PrivacyBreachOperator breaches)
    : IRequestHandler<NotifyPrivacyBreachSubjectsCommand, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(NotifyPrivacyBreachSubjectsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return breaches.ApplyAsync(request.Id, (breach, now) => breach.NotifySubjects(request.NotifiedAt ?? now), cancellationToken);
    }
}
