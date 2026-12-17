// <copyright file="CompleteQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="CompleteQmcWorkOrderCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="plans">The maintenance plans.</param>
/// <param name="meterReadings">The meter readings.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="plantStatus">The status keeper of the plants.</param>
/// <param name="sender">The commands of the asset module.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteQmcWorkOrderCommandHandler(IRepository<QmcWorkOrderDetail> details, IRepository<QmcWorkOrderTask> tasks, IRepository<MaintenancePlan> plans, IRepository<AssetMeterReading> meterReadings, QmcWorkOrderDesk desk, PlantStatusRefresher plantStatus, ISender sender, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(CompleteQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private decimal Downtime(MaintenanceWorkOrder order, QmcWorkOrderDetail detail)
    {
        var elapsed = order.DowntimeStartedAt is { } stopped ? (decimal)Math.Abs((clock.UtcNow - stopped).TotalMinutes) : 0m;
        return AssetFormat.Round2(Math.Max(elapsed, detail.ManualDowntimeMinutes) / 60m);
    }

    private async Task RequireTasksDoneAsync(Guid workOrderId, CancellationToken cancellationToken)
    {
        var pending = await tasks.ListAsync(x => x.WorkOrderId == workOrderId && x.IsRequired && !x.IsDone, cancellationToken).ConfigureAwait(false);
        if (pending.Count > 0)
        {
            throw QmcErrors.WorkOrderTasksPending(pending.Count, string.Join(", ", pending.OrderBy(x => x.SortOrder).Select(x => x.Title)));
        }
    }

    private async Task RecordMeterAsync(MaintenanceWorkOrder order, decimal? value, CancellationToken cancellationToken)
    {
        if (value is not { } reading || reading < 0m || order.PlanId is not { } planId
            || await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) is not { MeterCode: { } meter })
        {
            return;
        }

        var assetId = order.AssetId;
        var earlier = await meterReadings.ListAsync(x => x.AssetId == assetId && x.MeterCode == meter, cancellationToken).ConfigureAwait(false);
        if (earlier.Count > 0 && reading <= earlier.Max(x => x.ReadingValue))
        {
            return;
        }

        var entry = new AssetMeterReading
        {
            AssetId = assetId,
            MeterCode = meter,
            ReadingValue = AssetFormat.Round2(reading),
            ReadAt = clock.UtcNow,
            Source = "manual",
            RecordedByUserId = user.UserId,
        };
        await meterReadings.AddAsync(entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(CompleteQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireOpenAsync(request.Completion.Id, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        await RequireTasksDoneAsync(order.Id, cancellationToken).ConfigureAwait(false);
        await RecordMeterAsync(order, request.Completion.MeterReading.Value, cancellationToken).ConfigureAwait(false);
        var completion = request.Completion with
        {
            DowntimeHours = request.Completion.DowntimeHours.Value is { } given ? new Optional<decimal?>(given) : new Optional<decimal?>(Downtime(order, detail)),
            ResolutionNotes = new Optional<string?>(request.Completion.ResolutionNotes.Value ?? request.Remedy.Value),
        };
        _ = await sender.Send(completion, cancellationToken).ConfigureAwait(false);
        detail.ExtendedStatus = "completed";
        detail.Cause = request.Cause.Value ?? detail.Cause;
        detail.Remedy = request.Remedy.Value ?? detail.Remedy;
        detail.FailureCode = request.FailureCode.Value ?? detail.FailureCode;
        detail.WaitingPartsSince = null;
        details.Update(detail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await plantStatus.RefreshAsync(order.AssetId, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
