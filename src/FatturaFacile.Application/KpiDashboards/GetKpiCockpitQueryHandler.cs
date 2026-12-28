// <copyright file="GetKpiCockpitQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// Handles <see cref="GetKpiCockpitQuery"/>: access first, then each indicator with its comparison, money converted at the
/// average rate (flows) or the closing rate (positions). Figures are computed live.
/// </summary>
/// <param name="session">The request context.</param>
/// <param name="layouts">The layouts.</param>
/// <param name="calculators">The calculators.</param>
/// <param name="treasury">The exchange rates.</param>
/// <param name="alerts">The threshold rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetKpiCockpitQueryHandler(
    KpiSession session,
    KpiLayouts layouts,
    KpiCalculators calculators,
    KpiTreasuryData treasury,
    KpiAlertEvaluator alerts,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<GetKpiCockpitQuery, KpiCockpitDto>
{
    /// <inheritdoc/>
    public Task<KpiCockpitDto> Handle(GetKpiCockpitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureOpens(KpiAccess access, string role)
    {
        if (!access.CanOpen(role))
        {
            throw KpiErrors.AccessDenied();
        }
    }

    private async Task<(KpiDashboard Dashboard, IReadOnlyList<KpiWidget> Widgets)> ResolveAsync(GetKpiCockpitQuery request, KpiAccess access, CancellationToken cancellationToken)
    {
        if (request.DashboardId is { } id)
        {
            var chosen = await layouts.RequireAsync(Guid.Parse(id), cancellationToken).ConfigureAwait(false);
            EnsureOpens(access, chosen.RoleCode);
            return (chosen, await layouts.WidgetsAsync(chosen.Id, cancellationToken).ConfigureAwait(false));
        }

        var role = request.Role ?? KpiVocabulary.Ceo;
        EnsureOpens(access, role);
        return await layouts.OfRoleAsync(role, cancellationToken).ConfigureAwait(false);
    }

    private async Task<KpiWidgetDto> ComputeAsync(
        KpiWidget widget,
        KpiDefinition kpi,
        KpiFilter filter,
        KpiAccess access,
        KpiFxRate rate,
        CancellationToken cancellationToken)
    {
        var context = new KpiWidgetContext(filter, access, kpi.IsMonetary ? rate.Rate : 1m);
        var calculator = calculators.For(kpi.Code);
        var headline = await calculator.HeadlineAsync(kpi.Code, filter, cancellationToken).ConfigureAwait(false);
        var data = await calculator.PayloadAsync(kpi.Code, context, cancellationToken).ConfigureAwait(false);
        var prior = filter.Prior() is { } before ? await calculator.HeadlineAsync(kpi.Code, before, cancellationToken).ConfigureAwait(false) : null;
        Func<decimal, decimal> convert = kpi.IsMonetary ? context.Money : KpiMath.Round;
        decimal? Convert(decimal? value) => value is { } v ? convert(v) : null;

        var value = Convert(headline);

        // Compared with the budget, the reference is the budget of the period, already in the display currency.
        var priorValue = string.Equals(filter.Comparison, KpiVocabulary.Budget, StringComparison.Ordinal)
            ? data.GetValueOrDefault("budget_value") as decimal?
            : Convert(prior);
        var delta = value - priorValue;

        return new KpiWidgetDto(
            widget.Id,
            kpi.Code,
            kpi.Role,
            widget.WidgetType,
            widget.SortOrder,
            new KpiPositionDto(widget.GridX, widget.GridY, widget.GridW, widget.GridH),
            KpiLayouts.DrillDownTemplate(kpi.Code),
            kpi.SourceDocumentType,
            value,
            new KpiComparisonDto(
                filter.Comparison,
                priorValue,
                delta is { } d ? KpiMath.Round(d) : null,
                delta is { } change && priorValue is { } reference && reference != 0m ? KpiMath.Round(change / Math.Abs(reference) * 100m) : null),
            kpi.IsMonetary ? new KpiFxAppliedDto(rate.Kind, rate.Rate, rate.Available) : null,
            await alerts.EvaluateAsync(kpi, headline, cancellationToken).ConfigureAwait(false),
            data);
    }

    private async Task<KpiCockpitDto> HandleCoreAsync(GetKpiCockpitQuery request, CancellationToken cancellationToken)
    {
        var access = await session.AccessAsync(cancellationToken).ConfigureAwait(false);
        var (dashboard, widgets) = await ResolveAsync(request, access, cancellationToken).ConfigureAwait(false);
        var filter = await session.FilterAsync(request.Filter, access, cancellationToken).ConfigureAwait(false);
        var fx = await treasury.FxAsync(cancellationToken).ConfigureAwait(false);
        var average = fx.Rate(filter.Currency, filter.From, filter.To, closing: false);
        var closing = fx.Rate(filter.Currency, filter.From, filter.To, closing: true);

        List<KpiWidgetDto> computed = [];
        foreach (var widget in widgets)
        {
            if (KpiCatalogue.Find(widget.KpiCode) is { } kpi && access.CanOpen(kpi.Role))
            {
                computed.Add(await ComputeAsync(widget, kpi, filter, access, kpi.IsStock ? closing : average, cancellationToken).ConfigureAwait(false));
            }
        }

        // Stores the preconfigured cockpit created on first use and the breaches raised.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new KpiCockpitDto(
            mapper.Map<KpiDashboardDto>(dashboard),
            new KpiFilterDto(filter.From, filter.To, filter.Comparison, filter.CompanyIds, filter.CostCenterIds, filter.Currency, filter.Eliminate),
            new KpiFxDto(average, closing),
            computed,
            session.Now);
    }
}
