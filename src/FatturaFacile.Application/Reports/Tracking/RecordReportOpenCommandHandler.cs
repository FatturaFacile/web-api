// <copyright file="RecordReportOpenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Handles <see cref="RecordReportOpenCommand"/>.
/// </summary>
/// <param name="scope">The tracking scope.</param>
/// <param name="audit">The audit trail writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordReportOpenCommandHandler(
    ReportTrackingScope scope,
    ReportAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordReportOpenCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RecordReportOpenCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.DeliveryId, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid deliveryId, CancellationToken cancellationToken)
    {
        var delivery = await scope.OpenDeliveryAsync(deliveryId, cancellationToken).ConfigureAwait(false);
        if (delivery is null)
        {
            return Unit.Value;
        }

        delivery.RecordOpen(clock.UtcNow);
        await audit.RecordAsync(
            new ReportAuditEntry(ReportAuditEvents.EmailOpened)
            {
                UserId = delivery.UserId,
                DeliveryId = delivery.Id,
                RecipientEmail = delivery.RecipientEmail,
                PeriodKey = delivery.PeriodKey,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
