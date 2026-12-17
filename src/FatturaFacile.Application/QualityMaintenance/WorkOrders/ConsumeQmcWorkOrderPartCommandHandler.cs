// <copyright file="ConsumeQmcWorkOrderPartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="ConsumeQmcWorkOrderPartCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="sender">The commands of the asset module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConsumeQmcWorkOrderPartCommandHandler(IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, ISender sender, IUnitOfWork unitOfWork)
    : IRequestHandler<ConsumeQmcWorkOrderPartCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(ConsumeQmcWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(ConsumeQmcWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Issue.Id, cancellationToken).ConfigureAwait(false);
        _ = await sender.Send(request.Issue, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        if (string.Equals(detail.ExtendedStatus, "waiting_parts", StringComparison.Ordinal))
        {
            detail.ExtendedStatus = "in_progress";
            detail.WaitingPartsSince = null;
            details.Update(detail);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
