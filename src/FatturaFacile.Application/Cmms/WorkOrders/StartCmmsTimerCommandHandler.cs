// <copyright file="StartCmmsTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="StartCmmsTimerCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="mover">The lifecycle.</param>
/// <param name="timeLogs">The labour.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class StartCmmsTimerCommandHandler(CmmsWorkOrderDesk desk, CmmsWorkOrderMover mover, IRepository<CmmsWorkOrderTimeLog> timeLogs, ICurrentUserService user, IDateTimeProvider clock)
    : IRequestHandler<StartCmmsTimerCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(StartCmmsTimerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TransitionCmmsWorkOrderCommand Move(Guid id, string to) => new() { Id = id, To = new Optional<string?>(to) };

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(StartCmmsTimerCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        var userId = user.UserId;
        if (await timeLogs.AnyAsync(x => x.WorkOrderId == orderId && x.UserId == userId && x.EndedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.TimerAlreadyRunning();
        }

        var status = await desk.StatusAsync(order, cancellationToken).ConfigureAwait(false);
        if (string.Equals(status, CmmsWorkOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            await mover.MoveAsync(order, Move(order.Id, CmmsWorkOrderVocabulary.Open), cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(status, CmmsWorkOrderVocabulary.InProgress, StringComparison.Ordinal))
        {
            await mover.MoveAsync(order, Move(order.Id, CmmsWorkOrderVocabulary.InProgress), cancellationToken).ConfigureAwait(false);
        }

        await timeLogs.AddAsync(new CmmsWorkOrderTimeLog { WorkOrderId = orderId, UserId = userId, StartedAt = clock.UtcNow }, cancellationToken).ConfigureAwait(false);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
