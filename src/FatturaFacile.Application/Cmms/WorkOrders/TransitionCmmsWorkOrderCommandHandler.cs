// <copyright file="TransitionCmmsWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="TransitionCmmsWorkOrderCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="mover">The lifecycle.</param>
public sealed class TransitionCmmsWorkOrderCommandHandler(CmmsWorkOrderDesk desk, CmmsWorkOrderMover mover)
    : IRequestHandler<TransitionCmmsWorkOrderCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(TransitionCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(TransitionCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await mover.MoveAsync(order, request, cancellationToken).ConfigureAwait(false);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
