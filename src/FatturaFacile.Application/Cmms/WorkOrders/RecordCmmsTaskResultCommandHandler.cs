// <copyright file="RecordCmmsTaskResultCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="RecordCmmsTaskResultCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="tasks">The checklists.</param>
/// <param name="taskDetails">The measurement specifications and results.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordCmmsTaskResultCommandHandler(CmmsWorkOrderDesk desk, IRepository<QmcWorkOrderTask> tasks, IRepository<CmmsWorkOrderTaskDetail> taskDetails, ICurrentUserService user, IDateTimeProvider clock)
    : IRequestHandler<RecordCmmsTaskResultCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(RecordCmmsTaskResultCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Record(CmmsWorkOrderTaskDetail specification, RecordCmmsTaskResultCommand request)
    {
        switch (specification.TaskType)
        {
            case "measurement":
                var value = request.ResultValue.Value ?? throw CmmsErrors.TaskResultRequired("result_value");
                specification.ResultValue = value;
                specification.IsOk = (specification.MinValue is not { } min || value >= min) && (specification.MaxValue is not { } max || value <= max);
                break;
            case "text":
                var text = request.ResultText.Value;
                specification.ResultText = string.IsNullOrWhiteSpace(text) ? throw CmmsErrors.TaskResultRequired("result_text") : text;
                specification.IsOk = true;
                break;
            default:
                var ticked = request.ResultBoolean.Value ?? throw CmmsErrors.TaskResultRequired("result_boolean");
                specification.ResultBoolean = ticked;
                specification.IsOk = ticked;
                break;
        }
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(RecordCmmsTaskResultCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var taskId = request.TaskId;
        var orderId = order.Id;
        var found = await tasks.ListAsync(x => x.Id == taskId && x.WorkOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var task = found.Count > 0 ? found[0] : throw CmmsErrors.WorkOrderTaskNotFound();
        var rows = await taskDetails.ListAsync(x => x.TaskId == taskId, cancellationToken).ConfigureAwait(false);
        var specification = rows.Count > 0 ? rows[0] : new CmmsWorkOrderTaskDetail { TaskId = taskId };
        Record(specification, request);
        if (rows.Count > 0)
        {
            taskDetails.Update(specification);
        }
        else
        {
            await taskDetails.AddAsync(specification, cancellationToken).ConfigureAwait(false);
        }

        task.IsDone = true;
        task.DoneAt = clock.UtcNow;
        task.DoneBy = user.UserId;
        task.Notes = request.Notes.Value;
        tasks.Update(task);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
