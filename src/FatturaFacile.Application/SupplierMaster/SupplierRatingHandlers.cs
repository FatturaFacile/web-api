// <copyright file="SupplierRatingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads and recalculates vendor ratings.</summary>
/// <param name="access">The supplier access.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="rating">The rating.</param>
/// <param name="evaluator">The evaluator.</param>
/// <param name="roles">The role gate.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierRatingHandlers(
    SupplierAccess access,
    IRepository<Supplier> suppliers,
    VendorRatingService rating,
    SupplierComplianceEvaluator evaluator,
    SupplierMasterAccess roles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetSupplierRatingQuery, SupplierRatingView>,
      IRequestHandler<GetRatingHistoryQuery, IReadOnlyList<RatingHistoryDto>>,
      IRequestHandler<RecalculateRatingCommand, VendorRatingResult>,
      IRequestHandler<RecalculateAllRatingsCommand, int>
{
    private const int HistoryLimit = 60;

    /// <inheritdoc/>
    public Task<SupplierRatingView> Handle(GetSupplierRatingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetSupplierRatingCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RatingHistoryDto>> Handle(GetRatingHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetRatingHistoryCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<VendorRatingResult> Handle(RecalculateRatingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecalculateRatingCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> Handle(RecalculateAllRatingsCommand request, CancellationToken cancellationToken)
    {
        await roles.EnsureAsync("configure", cancellationToken).ConfigureAwait(false);
        var ids = (await suppliers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToList();
        var rated = 0;
        foreach (var id in ids)
        {
            var supplier = await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (supplier is null)
            {
                continue;
            }

            var (result, _) = await rating.RecalculateAsync(supplier, "scheduled", force: false, cancellationToken).ConfigureAwait(false);
            rated += result.Score is null ? 0 : 1;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rated;
    }

    private static VendorRatingComponents Components(SupplierRatingSnapshot s) => new(s.OtifScore, s.QualityScore, s.PriceScore, s.ComplianceScore);

    private static JsonElement? Element<T>(T value) =>
        JsonSerializer.SerializeToElement(value, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower });

    private static JsonElement? Parse(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static SupplierRatingView Unrated(VendorRatingResult fresh, PoEligibilityDto eligibility) => new()
    {
        Rated = false,
        Components = fresh.Components,
        Weights = Element(fresh.Weights),
        Sample = Element(fresh.Sample),
        Eligibility = eligibility,
    };

    private static SupplierRatingView Rated(SupplierRatingSnapshot snapshot, PoEligibilityDto eligibility) => new()
    {
        Rated = true,
        Id = snapshot.Id,
        CalculatedAt = snapshot.CalculatedAt,
        Trigger = snapshot.Trigger,
        Score = snapshot.Score,
        Tier = snapshot.Tier,
        Components = Components(snapshot),
        Weights = Parse(snapshot.Weights),
        Sample = Parse(snapshot.Sample),
        Eligibility = eligibility,
    };

    private async Task<SupplierRatingView> GetSupplierRatingCoreAsync(GetSupplierRatingQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var snapshot = await rating.LatestAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        VendorRatingResult? fresh = null;
        if (snapshot is null)
        {
            (fresh, snapshot) = await rating.RecalculateAsync(supplier, "first_view", force: false, cancellationToken).ConfigureAwait(false);
            if (snapshot is not null)
            {
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        var eligibility = await evaluator.EvaluateAsync(supplier, SupplierMasterRules.IssueStage, cancellationToken).ConfigureAwait(false);
        return snapshot is null ? Unrated(fresh!, eligibility) : Rated(snapshot, eligibility);
    }

    private async Task<IReadOnlyList<RatingHistoryDto>> GetRatingHistoryCoreAsync(GetRatingHistoryQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var rows = await rating.HistoryAsync(supplier.Id, HistoryLimit, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(s => new RatingHistoryDto(s.Id, s.CalculatedAt, s.Trigger, s.Score, s.Tier, Components(s)))];
    }

    private async Task<VendorRatingResult> RecalculateRatingCoreAsync(RecalculateRatingCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireEditableAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var (result, _) = await rating.RecalculateAsync(supplier, "manual", force: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
