// <copyright file="WaitQmcWorkOrderPartsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="WaitQmcWorkOrderPartsCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WaitQmcWorkOrderPartsCommandHandler(IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<WaitQmcWorkOrderPartsCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(WaitQmcWorkOrderPartsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(WaitQmcWorkOrderPartsCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, MaintenanceStatuses.InProgress, StringComparison.Ordinal))
        {
            throw QmcErrors.WorkOrderWaitNeedsInProgress(order.Status);
        }

        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        detail.ExtendedStatus = "waiting_parts";
        detail.WaitingPartsSince = clock.UtcNow;
        details.Update(detail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
