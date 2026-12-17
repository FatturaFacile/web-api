// <copyright file="EvaluateCmmsReordersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Handles <see cref="EvaluateCmmsReordersCommand"/>.</summary>
/// <param name="desk">The reorder desk.</param>
public sealed class EvaluateCmmsReordersCommandHandler(CmmsReorderDesk desk) : IRequestHandler<EvaluateCmmsReordersCommand, CmmsReorderEvaluationDto>
{
    /// <inheritdoc/>
    public async Task<CmmsReorderEvaluationDto> Handle(EvaluateCmmsReordersCommand request, CancellationToken cancellationToken)
    {
        var created = await desk.EvaluateAsync(productId: null, workOrderId: null, cancellationToken).ConfigureAwait(false);
        var described = await desk.DescribeAsync(created, cancellationToken).ConfigureAwait(false);
        return new CmmsReorderEvaluationDto(described.Count, described);
    }
}
