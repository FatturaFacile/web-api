// <copyright file="RunSubscriptionDunningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Handles <see cref="RunSubscriptionDunningCommand"/> (Laravel "DunningService::processDunning").
/// </summary>
/// <param name="runner">The dunning.</param>
public sealed class RunSubscriptionDunningCommandHandler(DunningRunner runner) : IRequestHandler<RunSubscriptionDunningCommand, DunningRunResultDto>
{
    /// <inheritdoc/>
    public Task<DunningRunResultDto> Handle(RunSubscriptionDunningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return runner.RunAsync(cancellationToken);
    }
}
