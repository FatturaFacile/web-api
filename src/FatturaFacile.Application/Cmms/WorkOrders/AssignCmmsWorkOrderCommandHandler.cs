// <copyright file="AssignCmmsWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="AssignCmmsWorkOrderCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The titles, statuses and causes.</param>
/// <param name="details">The CMMS work order details.</param>
public sealed class AssignCmmsWorkOrderCommandHandler(CmmsWorkOrderDesk desk, IRepository<MaintenanceWorkOrder> orders, IRepository<QmcWorkOrderDetail> qualityDetails, IRepository<CmmsWorkOrderDetail> details)
    : IRequestHandler<AssignCmmsWorkOrderCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(AssignCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(AssignCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        detail.AssignedToUserId = request.AssignedToUserId.Value ?? detail.AssignedToUserId;
        order.AssignedTechnicianId = request.TechnicianId.Value ?? order.AssignedTechnicianId;
        if (request.ScheduledFor.Value is { } planned)
        {
            detail.ScheduledFor = planned;
            order.ScheduledDate = detail.DueDate ?? DateOnly.FromDateTime(planned);
            var quality = await desk.QualityAsync(order, cancellationToken).ConfigureAwait(false);
            if (string.Equals(CmmsWorkOrderVocabulary.Status(order.Status, quality.ExtendedStatus), CmmsWorkOrderVocabulary.Open, StringComparison.Ordinal))
            {
                quality.ExtendedStatus = CmmsWorkOrderVocabulary.Scheduled;
                qualityDetails.Update(quality);
            }
        }

        details.Update(detail);
        orders.Update(order);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
