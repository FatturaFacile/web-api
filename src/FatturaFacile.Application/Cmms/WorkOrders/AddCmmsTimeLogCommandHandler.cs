// <copyright file="AddCmmsTimeLogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="AddCmmsTimeLogCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="timeLogs">The labour.</param>
/// <param name="user">The current user.</param>
public sealed class AddCmmsTimeLogCommandHandler(CmmsWorkOrderDesk desk, IRepository<CmmsWorkOrderTimeLog> timeLogs, ICurrentUserService user)
    : IRequestHandler<AddCmmsTimeLogCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(AddCmmsTimeLogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(AddCmmsTimeLogCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var start = request.StartedAt.Value!.Value;
        var end = request.EndedAt.Value!.Value;
        var log = new CmmsWorkOrderTimeLog
        {
            WorkOrderId = order.Id,
            UserId = user.UserId,
            StartedAt = start,
            EndedAt = end,
            Minutes = CmmsWorkOrderDesk.Minutes(start, end),
            Notes = request.Notes.Value,
        };
        await timeLogs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        await desk.RecalculateAsync(order, cancellationToken).ConfigureAwait(false);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
