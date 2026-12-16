// <copyright file="GetWorkOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="GetWorkOrderQuery"/>.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="parts">The spare parts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetWorkOrderQueryHandler(IRepository<MaintenanceWorkOrder> orders, IRepository<WorkOrderPart> parts, IMapper mapper)
    : IRequestHandler<GetWorkOrderQuery, MaintenanceWorkOrderDetailDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceWorkOrderDetailDto> Handle(GetWorkOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceWorkOrderDetailDto> HandleCoreAsync(GetWorkOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();
        var orderId = order.Id;
        var issued = await parts.ListAsync(p => p.WorkOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenanceWorkOrderDetailDto>(order) with
        {
            Parts = [.. issued.OrderBy(p => p.ConsumedAt).ThenBy(p => p.Id).Select(mapper.Map<WorkOrderPartDto>)],
        };
    }
}
