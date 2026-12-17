// <copyright file="GetArea10DashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>Handles <see cref="GetArea10DashboardQuery"/>.</summary>
/// <param name="reader">The indicator reader.</param>
/// <param name="records">The calendar.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="actions">The actions.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="orders">The work orders.</param>
/// <param name="plans">The maintenance plans.</param>
public sealed class GetArea10DashboardQueryHandler(QualityKpiReader reader, NonconformityBook records, IRepository<QualityNonconformity> nonconformities, IRepository<QualityCapaAction> actions, IRepository<QualityInstrument> instruments, IRepository<MaintenanceWorkOrder> orders, IRepository<MaintenancePlan> plans) : IRequestHandler<GetArea10DashboardQuery, Area10DashboardDto>
{
    private const int UpcomingDays = 30;

    private const int ListLimit = 10;

    /// <inheritdoc/>
    public Task<Area10DashboardDto> Handle(GetArea10DashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<Area10DashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var indicators = await reader.ReadAsync(today, cancellationToken).ConfigureAwait(false);
        var costed = await nonconformities
            .ListAsync(x => x.Status != QualityVocabulary.Cancelled && x.NonQualityCost != null, cancellationToken)
            .ConfigureAwait(false);
        var copq = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["CHF"] = 0m, ["EUR"] = 0m };
        foreach (var record in costed)
        {
            var currency = string.IsNullOrEmpty(record.CostCurrency) ? "CHF" : record.CostCurrency;
            copq[currency] = copq.GetValueOrDefault(currency) + record.NonQualityCost!.Value;
        }

        var statuses = QualityVocabulary.PendingActionStatuses.ToList();
        var lateActions = await actions.ListAsync(x => statuses.Contains(x.Status) && x.DueDate < today, cancellationToken).ConfigureAwait(false);
        var lateInstruments = await instruments
            .ListAsync(x => x.Status == QualityVocabulary.ActiveStatus && x.NextDueOn != null && x.NextDueOn < today, cancellationToken)
            .ConfigureAwait(false);
        var horizon = today.AddDays(UpcomingDays);
        var upcoming = await plans.ListAsync(x => x.IsActive && x.NextDueDate != null && x.NextDueDate <= horizon, cancellationToken).ConfigureAwait(false);
        var workOrders = await orders.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);

        return new Area10DashboardDto
        {
            AsOf = today,
            Qms = new Area10QmsDto
            {
                OpenNcrBySeverity = indicators.OpenNonconformities.BySeverity,
                Copq = copq.ToDictionary(p => p.Key, p => p.Value.ToString("F2", CultureInfo.InvariantCulture), StringComparer.Ordinal),
                OnTimeClosureRate = indicators.Capa.OnTimeRate,
                OverdueCalibrations = lateInstruments.Count,
            },
            Eam = MaintenanceKpiCalculator.Summarize([.. workOrders], today),
            Alerts = new Area10AlertsDto
            {
                OverdueCapa = [.. lateActions.OrderBy(a => a.DueDate).Take(ListLimit).Select(a => new Area10CapaAlertDto { Id = a.Id, Description = a.Title, DueDate = a.DueDate })],
                OverdueCalibrations =
                [
                    .. lateInstruments.OrderBy(i => i.NextDueOn).Take(ListLimit)
                        .Select(i => new Area10CalibrationAlertDto { Id = i.Id, Code = i.Code, Name = i.Name, NextDueOn = i.NextDueOn!.Value }),
                ],
                UpcomingPreventive =
                [
                    .. upcoming.OrderBy(p => p.NextDueDate).Take(ListLimit)
                        .Select(p => new Area10MaintenanceAlertDto { Id = p.Id, Name = p.Name, AssetId = p.AssetId, NextDueDate = p.NextDueDate!.Value }),
                ],
            },
        };
    }
}
