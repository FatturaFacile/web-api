// <copyright file="MarkPrivacyBreachNotificationNotRequiredCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="MarkPrivacyBreachNotificationNotRequiredCommand"/>.
/// </summary>
/// <param name="breaches">The breach operator.</param>
public sealed class MarkPrivacyBreachNotificationNotRequiredCommandHandler(PrivacyBreachOperator breaches)
    : IRequestHandler<MarkPrivacyBreachNotificationNotRequiredCommand, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(MarkPrivacyBreachNotificationNotRequiredCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return breaches.ApplyAsync(request.Id, (breach, _) => breach.MarkNotificationNotRequired(request.Reason!), cancellationToken);
    }
}
