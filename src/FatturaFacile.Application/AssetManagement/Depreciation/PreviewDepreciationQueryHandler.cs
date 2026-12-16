// <copyright file="PreviewDepreciationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>
/// Handles <see cref="PreviewDepreciationQuery"/> (Laravel "DepreciationEngineService::previewSchedule"): the depreciation of the book from
/// the period after the last one already charged until the book is fully depreciated, with the method, rate and convention of the book.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="schedules">The depreciation schedules.</param>
/// <param name="books">The book keeper.</param>
public sealed class PreviewDepreciationQueryHandler(IRepository<ManagedAsset> assets, IRepository<DepreciationSchedule> schedules, AssetBookKeeper books)
    : IRequestHandler<PreviewDepreciationQuery, IReadOnlyList<DepreciationPreviewRowDto>>
{
    private const int DefaultPeriods = 60;

    /// <inheritdoc/>
    public Task<IReadOnlyList<DepreciationPreviewRowDto>> Handle(PreviewDepreciationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>The last day of the latest period already charged to a ledger of an asset.</summary>
    /// <param name="schedules">The depreciation schedules.</param>
    /// <param name="assetId">The asset.</param>
    /// <param name="ledger">The canonical ledger type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The date, or <see langword="null"/> when nothing was charged.</returns>
    internal static async Task<DateOnly?> LatestScheduledEndAsync(IRepository<DepreciationSchedule> schedules, Guid assetId, string ledger, CancellationToken cancellationToken)
    {
        DateOnly? latest = null;
        foreach (var row in await schedules.ListAsync(s => s.AssetId == assetId && s.LedgerType == ledger, cancellationToken).ConfigureAwait(false))
        {
            if (DepreciationPeriod.TryParse(row.PeriodCode, row.PeriodType) is { } period && (latest is null || period.End > latest))
            {
                latest = period.End;
            }
        }

        return latest;
    }

    private async Task<IReadOnlyList<DepreciationPreviewRowDto>> HandleCoreAsync(PreviewDepreciationQuery request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.AssetId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        var ledger = AssetLedgers.Normalize(request.LedgerType.Value);
        var periodType = string.IsNullOrWhiteSpace(request.PeriodType.Value) ? "yearly" : request.PeriodType.Value;
        var periods = int.TryParse(request.Periods.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var count) ? count : DefaultPeriods;
        var units = decimal.TryParse(request.UnitsPerPeriod.Value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount) ? amount : 0m;
        var book = await books.BookForAsync(asset, ledger, persist: false, cancellationToken).ConfigureAwait(false);
        if (book.IsFullyDepreciated || book.DepreciationStartDate is not { } start)
        {
            return [];
        }

        var lastEnd = await LatestScheduledEndAsync(schedules, asset.Id, ledger, cancellationToken).ConfigureAwait(false);
        var from = lastEnd is { } end ? DepreciationPeriod.Containing(end.AddDays(1), periodType) : DepreciationPeriod.Containing(start, periodType);
        return
        [
            .. BookDepreciationCalculator.Project(book, from, Math.Max(1, periods), units).Select(row => new DepreciationPreviewRowDto
            {
                PeriodCode = row.PeriodCode,
                OpeningBookValue = AssetFormat.Money(row.OpeningBookValue),
                DepreciationAmount = AssetFormat.Money(row.DepreciationAmount),
                ClosingBookValue = AssetFormat.Money(row.ClosingBookValue),
                AccumulatedDepreciation = AssetFormat.Money(row.AccumulatedDepreciation),
            }),
        ];
    }
}
