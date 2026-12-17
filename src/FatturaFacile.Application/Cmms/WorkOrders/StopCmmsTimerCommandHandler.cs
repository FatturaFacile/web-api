// <copyright file="StopCmmsTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="StopCmmsTimerCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="timeLogs">The labour.</param>
/// <param name="user">The current user.</param>
public sealed class StopCmmsTimerCommandHandler(CmmsWorkOrderDesk desk, IRepository<CmmsWorkOrderTimeLog> timeLogs, ICurrentUserService user)
    : IRequestHandler<StopCmmsTimerCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(StopCmmsTimerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(StopCmmsTimerCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        var userId = user.UserId;
        var running = await timeLogs.ListAsync(x => x.WorkOrderId == orderId && x.UserId == userId && x.EndedAt == null, cancellationToken).ConfigureAwait(false);
        desk.CloseLog(running.Count > 0 ? running[0] : throw CmmsErrors.TimerNotRunning());
        await desk.RecalculateAsync(order, cancellationToken).ConfigureAwait(false);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
