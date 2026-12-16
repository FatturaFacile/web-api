// <copyright file="CreateWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="CreateWorkOrderCommand"/>.</summary>
/// <param name="opener">The opener of work orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWorkOrderCommandHandler(WorkOrderOpener opener, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateWorkOrderCommand, MaintenanceWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceWorkOrderDto> Handle(CreateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceWorkOrderDto> HandleCoreAsync(CreateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var draft = new WorkOrderDraft(
            request.AssetId.Value!.Value,
            request.MaintenanceType.Value ?? "preventive",
            request.Priority.Value ?? "medium",
            request.ScheduledDate.Value,
            request.PlanId.Value,
            request.AssignedTechnicianId.Value,
            request.ProblemDescription.Value,
            request.EstimatedCost.Value ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenanceWorkOrderDto>(order);
    }
}
