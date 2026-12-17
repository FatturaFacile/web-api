// <copyright file="StartQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="StartQmcWorkOrderCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="plantStatus">The status keeper of the plants.</param>
/// <param name="sender">The commands of the asset module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartQmcWorkOrderCommandHandler(IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, PlantStatusRefresher plantStatus, ISender sender, IUnitOfWork unitOfWork)
    : IRequestHandler<StartQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(StartQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(StartQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        var stops = request.StopsAsset.Value ?? detail.StopsAsset;
        _ = await sender.Send(new StartWorkOrderCommand { Id = order.Id, StopsAsset = new Optional<bool?>(stops) }, cancellationToken).ConfigureAwait(false);
        detail.ExtendedStatus = "in_progress";
        detail.StopsAsset = stops;
        detail.WaitingPartsSince = null;
        details.Update(detail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await plantStatus.RefreshAsync(order.AssetId, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
