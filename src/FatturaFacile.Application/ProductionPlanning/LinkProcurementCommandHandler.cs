// <copyright file="LinkProcurementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="LinkProcurementCommand"/>.</summary>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="reader">The item names.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkProcurementCommandHandler(
    IRepository<ManufacturingMrpPlannedOrder> plannedOrders,
    PlanningItemNames reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<LinkProcurementCommand, MrpPlannedOrderDto>
{
    /// <inheritdoc/>
    public Task<MrpPlannedOrderDto> Handle(LinkProcurementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrpPlannedOrderDto> HandleCoreAsync(LinkProcurementCommand request, CancellationToken cancellationToken)
    {
        var planned = await plannedOrders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlanningErrors.PlannedOrderNotFound();
        if (!string.Equals(planned.OrderType, "buy", StringComparison.Ordinal) || !string.Equals(planned.Status, ManufacturingMrpPlannedOrder.Planned, StringComparison.Ordinal))
        {
            throw PlanningErrors.NotSuggestion();
        }

        planned.Status = ManufacturingMrpPlannedOrder.Converted;
        planned.ProcurementDocumentType = request.ProcurementDocumentType.Value;
        planned.ProcurementDocumentId = request.ProcurementDocumentId.Value;
        planned.ConvertedAt = clock.UtcNow;
        planned.ConvertedBy = currentUser.UserId;
        plannedOrders.Update(planned);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.DescribeAsync([planned], cancellationToken).ConfigureAwait(false))[0];
    }
}
