// <copyright file="ResolveAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Handles <see cref="ResolveAlertCommand"/> (Laravel "AlertService::resolve").</summary>
/// <param name="alerts">The alerts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ResolveAlertCommandHandler(IRepository<LiquidityAlert> alerts, IUnitOfWork unitOfWork, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<ResolveAlertCommand, LiquidityAlertDto>
{
    /// <inheritdoc/>
    public Task<LiquidityAlertDto> Handle(ResolveAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LiquidityAlertDto> HandleCoreAsync(ResolveAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LiquidityPlanningErrors.AlertNotFound();
        if (!string.Equals(alert.Status, LiquidityAlertStatuses.Resolved, StringComparison.Ordinal))
        {
            alert.Status = LiquidityAlertStatuses.Resolved;
            alert.ResolvedAt = clock.UtcNow;
            alerts.Update(alert);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<LiquidityAlertDto>(alert);
    }
}
