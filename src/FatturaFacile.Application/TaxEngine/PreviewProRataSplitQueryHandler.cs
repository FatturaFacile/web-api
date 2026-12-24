// <copyright file="PreviewProRataSplitQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="PreviewProRataSplitQuery"/> with the calculator of the determination.</summary>
/// <param name="reference">The codes and rules.</param>
public sealed class PreviewProRataSplitQueryHandler(TaxReferenceReader reference) : IRequestHandler<PreviewProRataSplitQuery, ProRataPreviewDto>
{
    /// <inheritdoc/>
    public Task<ProRataPreviewDto> Handle(PreviewProRataSplitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProRataPreviewDto> HandleCoreAsync(PreviewProRataSplitQuery request, CancellationToken cancellationToken)
    {
        var codes = await reference.CodesAsync(cancellationToken).ConfigureAwait(false);
        var code = codes.GetValueOrDefault(request.VatCode!) ?? throw TaxEngineErrors.VatCodeNotFound();
        var start = request.ServicePeriodStartDate!.Value;
        var end = request.ServicePeriodEndDate!.Value;
        var currency = request.Currency!.ToUpperInvariant();
        var method = string.IsNullOrEmpty(request.AllocationMethod) ? TaxAllocationMethods.DayCount : request.AllocationMethod;
        var split = ProRataSplitCalculator.Split(code, start, end, request.NetAmount!.Value, currency, method);

        return new ProRataPreviewDto(
            new TaxVatCodeDto(code.Code, code.Name(TaxDeterminationService.RequestLocale().Language), code.Country, code.Category),
            start,
            end,
            currency,
            end.DayNumber - start.DayNumber + 1,
            code.Intervals
                .Where(i => i.ValidFrom <= end && (i.ValidTo is null || i.ValidTo >= start))
                .Select(i => new TaxRateIntervalDto(i.Id, code.Code, i.ValidFrom, i.ValidTo, i.Rate, i.EstvFormCode, i.SdiNaturaCode)).ToList(),
            split.IsProRataSplit,
            split.BoundaryDates,
            split.AllocationMethod,
            split.TotalUnits,
            split.TotalNetAmount,
            split.TotalVatAmount,
            split.TotalGrossAmount,
            split.RoundingAdjustment,
            split.Lines);
    }
}
