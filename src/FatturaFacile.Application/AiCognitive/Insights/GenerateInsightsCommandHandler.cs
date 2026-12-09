// <copyright file="GenerateInsightsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Handles <see cref="GenerateInsightsCommand"/> (Laravel "GeneratePredictiveInsightsHandler"): the recommendations, the optional anomaly
/// scan of the last 30 days and the audit of the run.
/// </summary>
/// <param name="insights">The predictive insights.</param>
/// <param name="anomalies">The anomaly guard.</param>
/// <param name="auditor">The audit trail.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateInsightsCommandHandler(
    PredictiveInsightsService insights,
    AnomalyGuardService anomalies,
    AiAuditor auditor,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateInsightsCommand, InsightCounts>
{
    /// <inheritdoc/>
    public Task<InsightCounts> Handle(GenerateInsightsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsightCounts> HandleCoreAsync(GenerateInsightsCommand command, CancellationToken cancellationToken)
    {
        var counts = await insights.GenerateAsync(currentUser.UserId, cancellationToken).ConfigureAwait(false);
        if (command.WithAnomalyScan.Or(fallback: null) ?? true)
        {
            var found = await anomalies.ScanTenantAsync(AnomalyGuardService.DefaultScanDays, cancellationToken).ConfigureAwait(false);
            counts = counts with { Anomalies = found.Count };
        }

        var payload = JsonSerializer.Serialize(new { cash_flow = counts.CashFlow, late_payment = counts.LatePayment, churn = counts.Churn, reorder = counts.Reorder, anomalies = counts.Anomalies });
        _ = await auditor
            .RecordAsync(AiAuditEvents.InsightsGenerated, new AiAuditDetails(currentUser.UserId, PayloadJson: payload), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return counts;
    }
}
