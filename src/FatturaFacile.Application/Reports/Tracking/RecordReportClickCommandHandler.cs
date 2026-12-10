// <copyright file="RecordReportClickCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Handles <see cref="RecordReportClickCommand"/>.
/// </summary>
/// <param name="scope">The tracking scope.</param>
/// <param name="audit">The audit trail writer.</param>
/// <param name="options">The link settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordReportClickCommandHandler(
    ReportTrackingScope scope,
    ReportAuditWriter audit,
    IOptions<ReportLinkOptions> options,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordReportClickCommand, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(RecordReportClickCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(RecordReportClickCommand command, CancellationToken cancellationToken)
    {
        var path = ReportClickTargets.Sanitize(command.Target);
        var redirect = options.Value.FrontendUrl.TrimEnd('/') + path;
        var delivery = await scope.OpenDeliveryAsync(command.DeliveryId, cancellationToken).ConfigureAwait(false);
        if (delivery is null)
        {
            return redirect;
        }

        delivery.RecordClick(clock.UtcNow);
        await audit.RecordAsync(
            new ReportAuditEntry(ReportAuditEvents.LinkClicked)
            {
                UserId = delivery.UserId,
                DeliveryId = delivery.Id,
                RecipientEmail = delivery.RecipientEmail,
                PeriodKey = delivery.PeriodKey,
                Metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["target"] = path },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return redirect;
    }
}
