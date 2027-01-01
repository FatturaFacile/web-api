// <copyright file="VendorRatingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The dashboard, scorecards, recalculation and profile of the vendor rating.</summary>
/// <param name="store">The records.</param>
/// <param name="recorder">The rating.</param>
/// <param name="gate">The role checks.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class VendorRatingHandlers(
    VendorRatingStore store,
    VendorRatingRecorder recorder,
    SupplierPortalGate gate,
    SupplierComplianceAudit audit,
    SupplierPortalContext context)
    : IRequestHandler<ListVendorRatingDashboardQuery, VendorRatingDashboardDto>,
      IRequestHandler<GetVendorScorecardQuery, VendorScorecardDto>,
      IRequestHandler<ListVendorRatingSnapshotsQuery, GridPagedResult<VendorRatingSnapshotDto>>,
      IRequestHandler<RecalculateVendorRatingCommand, VendorRatingSnapshotDto>,
      IRequestHandler<RecalculateAllVendorRatingsCommand, int>,
      IRequestHandler<CaptureScheduledVendorRatingsCommand, int>,
      IRequestHandler<GetVendorRatingProfileQuery, VendorRatingProfileDto>,
      IRequestHandler<SaveVendorRatingProfileCommand, VendorRatingProfileDto>
{
    private const int TrendPoints = 24;

    /// <inheritdoc/>
    public Task<VendorRatingDashboardDto> Handle(ListVendorRatingDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DashboardAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<VendorScorecardDto> Handle(GetVendorScorecardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ScorecardAsync(request.SupplierId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<VendorRatingSnapshotDto>> Handle(ListVendorRatingSnapshotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HistoryAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<VendorRatingSnapshotDto> Handle(RecalculateVendorRatingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecalculateAsync(request.SupplierId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> Handle(RecalculateAllVendorRatingsCommand request, CancellationToken cancellationToken)
    {
        var suppliers = await store.Suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        foreach (var supplier in suppliers)
        {
            _ = await recorder.CaptureAsync(supplier, VendorRatingVocabulary.ManualTrigger, keepEmpty: true, cancellationToken).ConfigureAwait(false);
        }

        return suppliers.Count;
    }

    /// <inheritdoc/>
    public async Task<int> Handle(CaptureScheduledVendorRatingsCommand request, CancellationToken cancellationToken)
    {
        var suppliers = await store.Suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (suppliers.Count == 0)
        {
            return 0;
        }

        _ = await recorder.EnsureProfileAsync(cancellationToken).ConfigureAwait(false);
        var written = 0;
        foreach (var supplier in suppliers)
        {
            written += await recorder.CaptureAsync(supplier, VendorRatingVocabulary.ScheduledTrigger, keepEmpty: false, cancellationToken).ConfigureAwait(false) is null ? 0 : 1;
        }

        return written;
    }

    /// <inheritdoc/>
    public async Task<VendorRatingProfileDto> Handle(GetVendorRatingProfileQuery request, CancellationToken cancellationToken) =>
        VendorRatingMapping.ToDto(await recorder.EnsureProfileAsync(cancellationToken).ConfigureAwait(false));

    /// <inheritdoc/>
    public Task<VendorRatingProfileDto> Handle(SaveVendorRatingProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveProfileAsync(request.Input, cancellationToken);
    }

    private static VendorRatingRowDto Row(Supplier supplier, VendorRatingSnapshot? snapshot) => new(
        supplier.Id,
        supplier.SupplierCode,
        supplier.CompanyName,
        supplier.Status,
        supplier.QualificationStatus,
        snapshot?.Tier is not null,
        snapshot?.Id,
        snapshot?.Tier,
        VendorRatingMath.Text(snapshot?.TotalScore),
        VendorRatingMath.Text(snapshot?.ScoreDelta),
        snapshot?.PreviousTier,
        snapshot is null ? 0 : VendorRatingMapping.Blocking(snapshot).Count,
        snapshot?.ComputedAt);

    private static bool Matches((Supplier Supplier, VendorRatingSnapshot? Snapshot) row, ListVendorRatingDashboardQuery query) =>
        MatchesSearch(row.Supplier, query.Search?.Trim()) && MatchesTier(row.Snapshot, query.Tier) && WithinScores(row.Snapshot?.TotalScore, query);

    private static bool MatchesSearch(Supplier supplier, string? search) =>
        string.IsNullOrEmpty(search)
        || supplier.CompanyName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || supplier.SupplierCode.Contains(search, StringComparison.OrdinalIgnoreCase);

    private static bool MatchesTier(VendorRatingSnapshot? snapshot, string? tier) =>
        string.IsNullOrEmpty(tier) || string.Equals(snapshot?.Tier ?? VendorRatingVocabulary.Unrated, tier, StringComparison.Ordinal);

    private static bool WithinScores(decimal? score, ListVendorRatingDashboardQuery query) =>
        (query.MinScore is null || score >= query.MinScore) && (query.MaxScore is null || score <= query.MaxScore);

    private static IEnumerable<(Supplier Supplier, VendorRatingSnapshot? Snapshot)> Order(
        IEnumerable<(Supplier Supplier, VendorRatingSnapshot? Snapshot)> rows,
        string? sort,
        bool ascending)
    {
        var rated = rows.OrderBy(r => r.Snapshot is null);
        var sorted = sort switch
        {
            "name" => ascending ? rated.ThenBy(r => r.Supplier.CompanyName, StringComparer.OrdinalIgnoreCase) : rated.ThenByDescending(r => r.Supplier.CompanyName, StringComparer.OrdinalIgnoreCase),
            "tier" => ascending
                ? rated.ThenBy(r => VendorRatingMath.Rank(r.Snapshot?.Tier)).ThenBy(r => r.Snapshot?.TotalScore)
                : rated.ThenByDescending(r => VendorRatingMath.Rank(r.Snapshot?.Tier)).ThenByDescending(r => r.Snapshot?.TotalScore),
            "delta" => ascending ? rated.ThenBy(r => r.Snapshot?.ScoreDelta) : rated.ThenByDescending(r => r.Snapshot?.ScoreDelta),
            "computed_at" => ascending ? rated.ThenBy(r => r.Snapshot?.ComputedAt) : rated.ThenByDescending(r => r.Snapshot?.ComputedAt),
            _ => ascending ? rated.ThenBy(r => r.Snapshot?.TotalScore) : rated.ThenByDescending(r => r.Snapshot?.TotalScore),
        };
        return sorted.ThenBy(r => r.Supplier.CompanyName, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.Supplier.Id);
    }

    private async Task<VendorRatingDashboardDto> DashboardAsync(ListVendorRatingDashboardQuery query, CancellationToken cancellationToken)
    {
        // Filtered and sorted in memory: SQLite cannot order decimals, and a company has a bounded number of suppliers.
        var suppliers = await store.Suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var latest = (await store.Snapshots.ListAsync(s => s.IsLatest, cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.SupplierId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.ComputedAt).First());
        List<(Supplier Supplier, VendorRatingSnapshot? Snapshot)> all = [.. suppliers.Select(s => (s, latest.GetValueOrDefault(s.Id)))];
        int Count(string? tier) => all.Count(r => string.Equals(r.Snapshot?.Tier, tier, StringComparison.Ordinal));
        var distribution = new VendorRatingDistributionDto(
            Count(VendorRatingVocabulary.TierA),
            Count(VendorRatingVocabulary.TierB),
            Count(VendorRatingVocabulary.TierC),
            Count(VendorRatingVocabulary.Blocked),
            Count(tier: null),
            all.Count);

        var ascending = string.Equals(query.Direction, "asc", StringComparison.Ordinal);
        var filtered = Order(all.Where(r => Matches(r, query)), query.Sort, ascending).ToList();
        var page = Math.Max(1, query.Page ?? 1);
        var size = Math.Clamp(query.PerPage ?? 25, 1, 100);
        IReadOnlyList<VendorRatingRowDto> items = [.. filtered.Skip((page - 1) * size).Take(size).Select(r => Row(r.Supplier, r.Snapshot))];
        return new(new GridPagedResult<VendorRatingRowDto>(items, filtered.Count, page, size), distribution);
    }

    private async Task<Supplier> SupplierAsync(Guid id, CancellationToken cancellationToken) =>
        await store.Suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");

    private async Task<VendorScorecardDto> ScorecardAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(supplierId, cancellationToken).ConfigureAwait(false);
        var history = await store.Snapshots.ListAsync(s => s.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        var current = history.FirstOrDefault(s => s.IsLatest);
        IReadOnlyList<VendorRatingTrendPointDto> trend =
        [
            .. history
                .OrderByDescending(s => s.ComputedAt)
                .Take(TrendPoints)
                .Reverse()
                .Select(s => new VendorRatingTrendPointDto(s.Id, s.PeriodTo, s.ComputedAt, s.Trigger, VendorRatingMath.Text(s.TotalScore), s.Tier)),
        ];
        var rules = await recorder.RulesAsync(cancellationToken).ConfigureAwait(false);
        return new(
            new VendorRatingSupplierDto(supplier.Id, supplier.SupplierCode, supplier.CompanyName, supplier.Status, supplier.QualificationStatus),
            current is null ? null : VendorRatingMapping.ToDto(current),
            trend,
            VendorRatingMapping.Values(rules));
    }

    private async Task<GridPagedResult<VendorRatingSnapshotDto>> HistoryAsync(ListVendorRatingSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var supplierId = supplier.Id;
        var query = store.Snapshots.Query().Where(s => s.SupplierId == supplierId);
        if (!string.IsNullOrEmpty(request.Trigger))
        {
            query = query.Where(s => s.Trigger == request.Trigger);
        }

        if (request.From is { } from)
        {
            query = query.Where(s => s.PeriodTo >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(s => s.PeriodTo <= to);
        }

        return await context.Paging.PageAsync<VendorRatingSnapshot, VendorRatingSnapshotDto>(
            query.OrderByDescending(s => s.ComputedAt).ThenByDescending(s => s.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<VendorRatingSnapshotDto>>([.. rows.Select(VendorRatingMapping.ToDto)]),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<VendorRatingSnapshotDto> RecalculateAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(supplierId, cancellationToken).ConfigureAwait(false);
        var snapshot = (await recorder.CaptureAsync(supplier, VendorRatingVocabulary.ManualTrigger, keepEmpty: true, cancellationToken).ConfigureAwait(false))!;
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["tier"] = snapshot.Tier, ["score"] = VendorRatingMath.Text(snapshot.TotalScore) };
        await audit.RecordAsync("VENDOR_RATING_RECALCULATED", nameof(Supplier), supplier.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return VendorRatingMapping.ToDto(snapshot);
    }

    private async Task<VendorRatingProfileDto> SaveProfileAsync(VendorRatingProfileInput input, CancellationToken cancellationToken)
    {
        await gate.RequireRatingProfileAsync(cancellationToken).ConfigureAwait(false);
        var profile = await recorder.EnsureProfileAsync(cancellationToken).ConfigureAwait(false);
        var weights = input.Weights!;
        var thresholds = input.Thresholds!;
        var rules = new VendorRatingRules(
            VendorRatingMath.Round(weights.Delivery!.Value),
            VendorRatingMath.Round(weights.Quality!.Value),
            VendorRatingMath.Round(weights.Price!.Value),
            VendorRatingMath.Round(weights.Compliance!.Value),
            VendorRatingMath.Round(thresholds.A!.Value),
            VendorRatingMath.Round(thresholds.B!.Value),
            VendorRatingMath.Round(thresholds.C!.Value),
            input.WindowMonths ?? profile.WindowMonths);
        var violations = VendorRatingMath.Violations(rules);
        if (violations.Count > 0)
        {
            var (code, field) = violations[0];
            throw SupplierPortalErrors.Invalid(code, field, "The vendor rating profile is not valid.");
        }

        profile.WeightDelivery = rules.Delivery;
        profile.WeightQuality = rules.Quality;
        profile.WeightPrice = rules.Price;
        profile.WeightCompliance = rules.Compliance;
        profile.ThresholdA = rules.ThresholdA;
        profile.ThresholdB = rules.ThresholdB;
        profile.ThresholdC = rules.ThresholdC;
        profile.WindowMonths = rules.WindowMonths;
        store.Profiles.Update(profile);
        await audit.RecordAsync("VENDOR_RATING_PROFILE_UPDATED", nameof(VendorRatingProfile), profile.Id, new Dictionary<string, object?>(StringComparer.Ordinal) { ["values"] = VendorRatingMapping.Values(rules) }, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return VendorRatingMapping.ToDto(profile);
    }
}
