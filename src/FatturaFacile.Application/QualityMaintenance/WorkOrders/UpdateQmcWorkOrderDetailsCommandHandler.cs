// <copyright file="UpdateQmcWorkOrderDetailsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="UpdateQmcWorkOrderDetailsCommand"/>.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateQmcWorkOrderDetailsCommandHandler(IRepository<MaintenanceWorkOrder> orders, IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateQmcWorkOrderDetailsCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(UpdateQmcWorkOrderDetailsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static T? Sent<T>(Messaging.Optional<T?> value, T? current) => value.HasValue ? value.Value : current;

    private static void Apply(QmcWorkOrderDetail detail, UpdateQmcWorkOrderDetailsCommand request)
    {
        detail.Title = Sent(request.Title, detail.Title);
        detail.FailureCode = Sent(request.FailureCode, detail.FailureCode);
        detail.Symptom = Sent(request.Symptom, detail.Symptom);
        detail.Cause = Sent(request.Cause, detail.Cause);
        detail.Remedy = Sent(request.Remedy, detail.Remedy);
        detail.NcrId = request.NcrId.HasValue ? request.NcrId.Value : detail.NcrId;
        detail.ConditionRuleId = request.ConditionRuleId.HasValue ? request.ConditionRuleId.Value : detail.ConditionRuleId;
        detail.StopsAsset = request.StopsAsset.Value ?? detail.StopsAsset;
    }

    private static void Plan(MaintenanceWorkOrder order, UpdateQmcWorkOrderDetailsCommand request)
    {
        order.Priority = request.Priority.Value ?? order.Priority;
        order.ScheduledDate = request.ScheduledDate.Value ?? order.ScheduledDate;
        order.ProblemDescription = Sent(request.ProblemDescription, order.ProblemDescription);
        order.AssignedTechnicianId = request.AssignedTechnicianId.HasValue ? request.AssignedTechnicianId.Value : order.AssignedTechnicianId;
        order.EstimatedCost = request.EstimatedCost.Value is { } cost ? AssetFormat.Round2(cost) : order.EstimatedCost;
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(UpdateQmcWorkOrderDetailsCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        Apply(detail, request);
        details.Update(detail);
        if (!order.IsLocked)
        {
            Plan(order, request);
            orders.Update(order);
        }

        if (request.TechnicianIds.HasValue)
        {
            var technicians = (request.TechnicianIds.Value ?? []).Select(Guid.Parse);
            if (order.AssignedTechnicianId is { } assigned)
            {
                technicians = technicians.Append(assigned);
            }

            await desk.SetTechniciansAsync(order.Id, technicians, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
