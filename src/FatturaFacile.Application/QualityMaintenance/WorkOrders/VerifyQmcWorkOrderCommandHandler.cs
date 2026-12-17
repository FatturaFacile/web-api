// <copyright file="VerifyQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="VerifyQmcWorkOrderCommand"/>.</summary>
/// <param name="details">The work order details.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyQmcWorkOrderCommandHandler(IRepository<QmcWorkOrderDetail> details, QmcWorkOrderDesk desk, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(VerifyQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(VerifyQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        var verified = string.Equals(detail.ExtendedStatus, "verified", StringComparison.Ordinal);
        if (!string.Equals(order.Status, MaintenanceStatuses.Completed, StringComparison.Ordinal) || verified)
        {
            throw QmcErrors.WorkOrderVerifyNeedsCompleted(verified ? "verified" : order.Status);
        }

        detail.ExtendedStatus = "verified";
        detail.VerifiedBy = user.UserId;
        detail.VerifiedAt = clock.UtcNow;
        details.Update(detail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
