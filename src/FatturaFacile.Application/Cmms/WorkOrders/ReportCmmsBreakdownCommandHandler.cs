// <copyright file="ReportCmmsBreakdownCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="ReportCmmsBreakdownCommand"/>.</summary>
/// <param name="writer">Creates work orders.</param>
/// <param name="desk">The work order desk.</param>
public sealed class ReportCmmsBreakdownCommandHandler(CmmsWorkOrderWriter writer, CmmsWorkOrderDesk desk)
    : IRequestHandler<ReportCmmsBreakdownCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(ReportCmmsBreakdownCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(ReportCmmsBreakdownCommand request, CancellationToken cancellationToken)
    {
        var order = await writer.CreateAsync(
            request,
            CmmsWorkOrderVocabulary.Corrective,
            CmmsWorkOrderVocabulary.Open,
            request.Priority.Value ?? "high",
            cancellationToken).ConfigureAwait(false);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
