// <copyright file="CancelQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="CancelQmcWorkOrderCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="plantStatus">The status keeper of the plants.</param>
/// <param name="sender">The commands of the asset module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelQmcWorkOrderCommandHandler(IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, PlantStatusRefresher plantStatus, ISender sender, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(CancelQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(CancelQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Cancellation.Id, cancellationToken).ConfigureAwait(false);
        _ = await sender.Send(request.Cancellation, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        detail.ExtendedStatus = "cancelled";
        detail.WaitingPartsSince = null;
        details.Update(detail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await plantStatus.RefreshAsync(order.AssetId, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
