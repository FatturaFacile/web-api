// <copyright file="EvaluateAlertsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Handles <see cref="EvaluateAlertsCommand"/>.</summary>
/// <param name="evaluator">The evaluator.</param>
public sealed class EvaluateAlertsCommandHandler(LiquidityAlertEvaluator evaluator) : IRequestHandler<EvaluateAlertsCommand, IReadOnlyList<LiquidityAlertDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LiquidityAlertDto>> Handle(EvaluateAlertsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return evaluator.EvaluateAsync(cancellationToken);
    }
}
