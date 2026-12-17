// <copyright file="CreateCmmsWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="CreateCmmsWorkOrderCommand"/>.</summary>
/// <param name="writer">Creates work orders.</param>
/// <param name="desk">The work order desk.</param>
public sealed class CreateCmmsWorkOrderCommandHandler(CmmsWorkOrderWriter writer, CmmsWorkOrderDesk desk)
    : IRequestHandler<CreateCmmsWorkOrderCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(CreateCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(CreateCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await writer.CreateAsync(
            request,
            request.Type.Value ?? CmmsWorkOrderVocabulary.Corrective,
            request.Status.Value ?? CmmsWorkOrderVocabulary.Open,
            request.Priority.Value ?? CmmsPlanVocabulary.DefaultPriority,
            cancellationToken).ConfigureAwait(false);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
