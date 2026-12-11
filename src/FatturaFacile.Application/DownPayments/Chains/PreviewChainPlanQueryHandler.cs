// <copyright file="PreviewChainPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="PreviewChainPlanQuery"/> (Laravel "ChainService::previewPlan"): the plan the wizard would build for a source, with
/// the checks of the plan (a plan never states more than the source holds).
/// </summary>
/// <param name="sources">The reader of the source documents.</param>
public sealed class PreviewChainPlanQueryHandler(ChainSourceResolver sources) : IRequestHandler<PreviewChainPlanQuery, PlanPreviewDto>
{
    /// <inheritdoc/>
    public Task<PlanPreviewDto> Handle(PreviewChainPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Plan, cancellationToken);
    }

    private async Task<PlanPreviewDto> HandleCoreAsync(ChainPlanSpec plan, CancellationToken cancellationToken)
    {
        var source = await sources.ResolveAsync(plan.SourceType.Value!, plan.SourceId.Value!.Value, plan.Contract.Value, cancellationToken).ConfigureAwait(false);
        var rows = InstallmentPlanner.Compute(source.Bases, ChainPlanInputs.Read(plan));
        return new PlanPreviewDto(
            new PlanSourceDto(source.Type, source.Id, source.Number, source.CustomerId, source.CustomerName, source.Currency, source.Jurisdiction),
            DocumentTotalsCalculator.Round(source.Bases.Sum(b => b.Net)),
            InstallmentPlanner.GrossOf(source.Bases),
            source.Bases.ToDictionary(b => b.Rate.ToString("0.00", CultureInfo.InvariantCulture), b => b.Net.ToString("0.00", CultureInfo.InvariantCulture), StringComparer.Ordinal),
            rows,
            DocumentTotalsCalculator.Round(rows.Where(r => !string.Equals(r.InstrumentType, InstrumentTypes.SecurityDeposit, StringComparison.Ordinal)).Sum(r => r.AmountGross)),
            DocumentTotalsCalculator.Round(rows.Sum(r => r.RoundingDrift)),
            InstallmentPlanner.TemplateNames);
    }
}
