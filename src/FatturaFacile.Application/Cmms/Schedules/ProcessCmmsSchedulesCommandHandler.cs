// <copyright file="ProcessCmmsSchedulesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Application.Cmms.Reorders;
using MediatR;

namespace FatturaFacile.Application.Cmms.Schedules;

/// <summary>Handles <see cref="ProcessCmmsSchedulesCommand"/>.</summary>
/// <param name="evaluator">The plan evaluator.</param>
/// <param name="desk">The reorder desk.</param>
public sealed class ProcessCmmsSchedulesCommandHandler(CmmsPlanEvaluator evaluator, CmmsReorderDesk desk)
    : IRequestHandler<ProcessCmmsSchedulesCommand, CmmsScheduleSummaryDto>
{
    /// <inheritdoc/>
    public async Task<CmmsScheduleSummaryDto> Handle(ProcessCmmsSchedulesCommand request, CancellationToken cancellationToken)
    {
        // Plans of other modules are left to their own scheduler.
        var orders = await evaluator.EvaluateOwnAsync(cancellationToken).ConfigureAwait(false);
        var reorders = await desk.EvaluateAsync(productId: null, workOrderId: null, cancellationToken).ConfigureAwait(false);
        return new CmmsScheduleSummaryDto(orders.Count, reorders.Count);
    }
}
