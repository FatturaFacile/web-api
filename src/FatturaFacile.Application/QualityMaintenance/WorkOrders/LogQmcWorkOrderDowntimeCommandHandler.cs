// <copyright file="LogQmcWorkOrderDowntimeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="LogQmcWorkOrderDowntimeCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LogQmcWorkOrderDowntimeCommandHandler(IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, IUnitOfWork unitOfWork)
    : IRequestHandler<LogQmcWorkOrderDowntimeCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(LogQmcWorkOrderDowntimeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(LogQmcWorkOrderDowntimeCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        detail.ManualDowntimeMinutes += request.Minutes.Value!.Value;
        details.Update(detail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
