// <copyright file="EvaluateCmmsPlansCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="EvaluateCmmsPlansCommand"/>.</summary>
/// <param name="evaluator">The plan evaluator.</param>
public sealed class EvaluateCmmsPlansCommandHandler(CmmsPlanEvaluator evaluator) : IRequestHandler<EvaluateCmmsPlansCommand, CmmsPlanEvaluationDto>
{
    /// <inheritdoc/>
    public async Task<CmmsPlanEvaluationDto> Handle(EvaluateCmmsPlansCommand request, CancellationToken cancellationToken)
    {
        var generated = await evaluator.EvaluateAsync(assetId: null, cancellationToken).ConfigureAwait(false);
        return new CmmsPlanEvaluationDto(generated.Count, generated);
    }
}
