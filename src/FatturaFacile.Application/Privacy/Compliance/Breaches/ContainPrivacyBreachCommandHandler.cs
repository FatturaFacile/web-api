// <copyright file="ContainPrivacyBreachCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="ContainPrivacyBreachCommand"/>.
/// </summary>
/// <param name="breaches">The breach operator.</param>
public sealed class ContainPrivacyBreachCommandHandler(PrivacyBreachOperator breaches)
    : IRequestHandler<ContainPrivacyBreachCommand, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(ContainPrivacyBreachCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return breaches.ApplyAsync(request.Id, (breach, now) => breach.Contain(request.MitigationMeasures, now), cancellationToken);
    }
}
