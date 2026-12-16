// <copyright file="AcknowledgeAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Handles <see cref="AcknowledgeAlertCommand"/> (Laravel "AlertService::acknowledge").</summary>
/// <param name="alerts">The alerts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AcknowledgeAlertCommandHandler(IRepository<LiquidityAlert> alerts, IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<AcknowledgeAlertCommand, LiquidityAlertDto>
{
    /// <inheritdoc/>
    public Task<LiquidityAlertDto> Handle(AcknowledgeAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LiquidityAlertDto> HandleCoreAsync(AcknowledgeAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LiquidityPlanningErrors.AlertNotFound();
        if (string.Equals(alert.Status, LiquidityAlertStatuses.Open, StringComparison.Ordinal))
        {
            alert.Status = LiquidityAlertStatuses.Acknowledged;
            alert.AcknowledgedAt = clock.UtcNow;
            alert.AcknowledgedBy = currentUser.UserId;
            alerts.Update(alert);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<LiquidityAlertDto>(alert);
    }
}
