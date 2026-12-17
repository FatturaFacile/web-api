// <copyright file="GetCmmsReliabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Cmms;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Handles <see cref="GetCmmsReliabilityQuery"/>.</summary>
/// <param name="reader">The report reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCmmsReliabilityQueryHandler(CmmsReportReader reader, IDateTimeProvider clock)
    : IRequestHandler<GetCmmsReliabilityQuery, IReadOnlyList<CmmsAssetReliabilityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CmmsAssetReliabilityDto>> Handle(GetCmmsReliabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CmmsAssetReliabilityDto>> HandleCoreAsync(GetCmmsReliabilityQuery request, CancellationToken cancellationToken)
    {
        var (from, to) = CmmsReportRules.Period(request.Scope, clock.UtcNow);
        var all = await reader.AssetsAsync(cancellationToken).ConfigureAwait(false);
        var scope = CmmsReportReader.Scope(all, request.Scope.AssetId);
        var failures = await reader.FailuresAsync(from, to, cancellationToken).ConfigureAwait(false);
        var chains = all.ToDictionary(x => x.Id, x => x.Chain);
        return
        [
            .. all
                .Where(x => (scope?.Contains(x.Id) ?? true) && (request.AssetLevel is null || string.Equals(x.Level, request.AssetLevel, StringComparison.Ordinal)))
                .Select(asset =>
                {
                    var below = failures.Where(x => chains.TryGetValue(x.AssetId, out var chain) && chain.Contains(asset.Id)).Select(x => x.Times);
                    return new CmmsAssetReliabilityDto(CmmsReliability.Calculate(below, from, to, asset.HoursPerDay, clock.UtcNow))
                    {
                        AssetId = asset.Id,
                        Code = asset.Code,
                        Name = asset.Name,
                        AssetLevel = asset.Level,
                        ParentId = asset.ParentId,
                        DirectFailures = failures.Count(x => x.AssetId == asset.Id),
                    };
                }),
        ];
    }
}
