// <copyright file="GetComplianceReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.SafeHarbour;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>
/// Handles <see cref="GetComplianceReportQuery"/> (Laravel "ComplianceReportService"): the OIC 32 (Nota Integrativa) or Swiss GAAP FER 27 disclosure of the
/// derivatives at the end of a year, with the safe harbour findings and rates of the year. Every derivative is shown with its last valuation of the year;
/// the movement of the hedge reserve is the difference of the effective portion between the last valuation of the year and the last one of the previous year.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="findings">The findings.</param>
/// <param name="rates">The safe harbour rates.</param>
/// <param name="profile">The profile of the active company.</param>
/// <param name="strategies">The accounting strategies.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetComplianceReportQueryHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxValuation> valuations,
    IRepository<FxComplianceFinding> findings,
    IRepository<FxSafeHarbourRate> rates,
    FxTenantProfile profile,
    FxAccountingStrategies strategies,
    IDateTimeProvider clock,
    IMapper mapper) : IRequestHandler<GetComplianceReportQuery, ComplianceReportDto>
{
    /// <inheritdoc/>
    public Task<ComplianceReportDto> Handle(GetComplianceReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplianceReportDto> HandleCoreAsync(GetComplianceReportQuery request, CancellationToken cancellationToken)
    {
        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        var year = int.TryParse(request.Year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var asked) ? asked : clock.UtcNow.Year;
        var jurisdiction = string.IsNullOrWhiteSpace(request.Jurisdiction) ? facts.Jurisdiction : request.Jurisdiction.Trim().ToUpperInvariant();
        var strategy = strategies.ForJurisdiction(jurisdiction);
        var yearEnd = new DateOnly(year, 12, 31);
        var previousEnd = new DateOnly(year - 1, 12, 31);

        var inScope = await contracts.ListAsync(
            c => c.Jurisdiction == jurisdiction && c.Status != FxContractStatuses.Draft && c.Status != FxContractStatuses.Cancelled && c.TradeDate <= yearEnd,
            cancellationToken).ConfigureAwait(false);
        var ids = inScope.Select(c => c.Id).ToList();
        var history = ids.Count == 0
            ? []
            : await valuations.ListAsync(v => ids.Contains(v.ContractId) && v.ValuationDate <= yearEnd, cancellationToken).ConfigureAwait(false);
        var rows = new List<FxDisclosureRow>();
        foreach (var contract in inScope.OrderBy(c => c.MaturityDate).ThenBy(c => c.ContractCode, StringComparer.Ordinal))
        {
            var own = history.Where(v => v.ContractId == contract.Id).OrderByDescending(v => v.ValuationDate).ToList();
            if (own.Count == 0)
            {
                continue;
            }

            var last = own[0];
            var previous = own.Find(v => v.ValuationDate <= previousEnd);
            var opening = previous?.EffectivePortion ?? 0m;
            var closing = last.EffectivePortion;
            rows.Add(new FxDisclosureRow
            {
                ContractId = contract.Id,
                ContractCode = contract.ContractCode,
                InstrumentType = contract.InstrumentType,
                HedgePurpose = contract.HedgePurpose,
                BuyCurrency = contract.BuyCurrency,
                SellCurrency = contract.SellCurrency,
                NotionalAmount = contract.NotionalAmount,
                MaturityDate = contract.MaturityDate,
                Underlying = contract.HedgedItemDescription,
                ValuationDate = last.ValuationDate,
                FairValue = last.FairValue,
                CarryingAmount = last.CarryingAmount,
                EffectivePortion = closing,
                IneffectivePortion = last.IneffectivePortion,
                HierarchyLevel = last.HierarchyLevel,
                ReserveOpening = FxFormat.Money(opening),
                ReserveMovement = FxFormat.Money(closing - opening),
                ReserveClosing = FxFormat.Money(closing),
            });
        }

        var from = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var until = from.AddYears(1);
        var ofYear = await findings.ListAsync(f => f.Rule == FxFindingRules.EstvSafeHarbour && f.CreatedAt >= from && f.CreatedAt < until, cancellationToken).ConfigureAwait(false);
        var yearRates = await rates.ListAsync(r => r.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        return new ComplianceReportDto
        {
            Year = year,
            Jurisdiction = jurisdiction,
            Standard = strategy.Standard,
            ReportingCurrency = facts.ReportingCurrency,
            Disclosure = strategy.Disclosure(rows, year),
            SafeHarbour = new SafeHarbourSummaryDto
            {
                Breaches = ofYear.Count(f => string.Equals(f.Status, FxSafeHarbourStatuses.Breach, StringComparison.Ordinal)),
                MissingRates = ofYear.Count(f => string.Equals(f.Status, FxSafeHarbourStatuses.MissingRate, StringComparison.Ordinal)),
                Blocked = ofYear.Count(f => f.Blocked),
                WithholdingTaxAtRisk = FxFormat.Money(ofYear.Sum(f => f.WithholdingTaxAmount)),
                Rates = [.. yearRates.OrderBy(r => r.Currency, StringComparer.Ordinal).ThenBy(r => r.Direction, StringComparer.Ordinal).Select(mapper.Map<SafeHarbourRateDto>)],
            },
        };
    }
}
