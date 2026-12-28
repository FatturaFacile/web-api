// <copyright file="AcknowledgeKpiAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Handles <see cref="AcknowledgeKpiAlertCommand"/>.</summary>
/// <param name="session">The request context.</param>
/// <param name="alerts">The breaches.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcknowledgeKpiAlertCommandHandler(
    KpiSession session,
    IRepository<KpiThresholdAlert> alerts,
    IUnitOfWork unitOfWork) : IRequestHandler<AcknowledgeKpiAlertCommand, KpiAcknowledgementDto>
{
    /// <inheritdoc/>
    public Task<KpiAcknowledgementDto> Handle(AcknowledgeKpiAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<KpiAcknowledgementDto> HandleCoreAsync(AcknowledgeKpiAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (alert is null || alert.TenantId != session.TenantId)
        {
            throw KpiErrors.AlertNotFound();
        }

        alert.Status = KpiVocabulary.Acknowledged;
        alert.AcknowledgedAt = session.Now;
        alert.AcknowledgedBy = session.UserId;
        alerts.Update(alert);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new KpiAcknowledgementDto(alert.Id, alert.Status);
    }
}
