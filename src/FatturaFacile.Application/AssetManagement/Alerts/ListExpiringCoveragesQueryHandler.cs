// <copyright file="ListExpiringCoveragesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Alerts;

/// <summary>Handles <see cref="ListExpiringCoveragesQuery"/>: open assets only, at most 500 by asset number.</summary>
/// <param name="assets">The assets.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListExpiringCoveragesQueryHandler(IRepository<ManagedAsset> assets, IQueryExecutor executor, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<ListExpiringCoveragesQuery, IReadOnlyList<ExpiringCoverageDto>>
{
    private const int DefaultDays = 30;
    private const int MaxDays = 365;
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ExpiringCoverageDto>> Handle(ListExpiringCoveragesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Horizon(string? value)
    {
        var parsed = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var given) ? given : 0;
        return value is null ? DefaultDays : Math.Clamp(parsed, 1, MaxDays);
    }

    private async Task<IReadOnlyList<ExpiringCoverageDto>> HandleCoreAsync(ListExpiringCoveragesQuery request, CancellationToken cancellationToken)
    {
        var days = Horizon(request.Days);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var until = today.AddDays(days);
        var from = QueryFlag.IsSet(request.Expired) ? DateOnly.MinValue : today;
        var closed = AssetStatuses.ClosedStatuses.ToList();
        var query = assets.Query()
            .Where(a => !closed.Contains(a.Status))
            .Where(a => (a.WarrantyExpiryDate >= from && a.WarrantyExpiryDate <= until) || (a.InsuranceExpiryDate >= from && a.InsuranceExpiryDate <= until))
            .OrderBy(a => a.AssetNumber)
            .Take(Limit);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(mapper.Map<ExpiringCoverageDto>)];
    }
}
