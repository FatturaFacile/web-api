// <copyright file="UpdateCmmsWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="UpdateCmmsWorkOrderCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The titles, statuses and causes.</param>
/// <param name="details">The CMMS work order details.</param>
public sealed class UpdateCmmsWorkOrderCommandHandler(CmmsWorkOrderDesk desk, IRepository<MaintenanceWorkOrder> orders, IRepository<QmcWorkOrderDetail> qualityDetails, IRepository<CmmsWorkOrderDetail> details)
    : IRequestHandler<UpdateCmmsWorkOrderCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(UpdateCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(UpdateCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var quality = await desk.QualityAsync(order, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        CmmsWorkOrderWriter.Apply(order, quality, detail, request);
        orders.Update(order);
        qualityDetails.Update(quality);
        details.Update(detail);
        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
