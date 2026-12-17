// <copyright file="InspectionOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Opens the inspections of the control plans that apply, without saving: the caller owns the unit of work.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="holds">The lot holds.</param>
/// <param name="plans">The control plans.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="products">The products.</param>
/// <param name="lots">The lots.</param>
/// <param name="calendar">The tenant calendar.</param>
public sealed class InspectionOpener(
    InspectionBook book,
    InspectionLotHolds holds,
    IRepository<QualityControlPlan> plans,
    IRepository<QualityInspection> inspections,
    IRepository<CatalogProduct> products,
    IRepository<StockLot> lots,
    ITenantCalendar calendar)
{
    /// <summary>Finds the active plans of a product at a stage: its own plans, else those of its category.</summary>
    /// <param name="stage">The trigger stage.</param>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plans, possibly none.</returns>
    public async Task<IReadOnlyList<QualityControlPlan>> ApplicableAsync(string stage, Guid productId, CancellationToken cancellationToken)
    {
        var candidates = await plans.ListAsync(x => x.TriggerStage == stage && x.IsActive, cancellationToken).ConfigureAwait(false);
        List<QualityControlPlan> own = [.. candidates.Where(x => x.ProductId == productId)];
        if (own.Count == 0 && candidates.Any(x => x.ProductId is null))
        {
            var product = await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false);
            own = [.. candidates.Where(x => x.ProductId is null && x.ProductCategoryId is not null && x.ProductCategoryId == product?.CategoryId)];
        }

        return [.. own.OrderBy(x => x.Code, StringComparer.Ordinal)];
    }

    /// <summary>Opens one inspection per plan and request, once per plan, source and lot; existing ones are returned.</summary>
    /// <param name="work">The plans with what they inspect; a source is named once per plan and lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspections.</returns>
    public Task<IReadOnlyList<QualityInspection>> OpenAsync(IReadOnlyList<(QualityControlPlan Plan, TriggerInspectionCommand Request)> work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        return OpenCoreAsync(work, cancellationToken);
    }

    private static (int Size, int? Accept, int? Reject) Sampling(QualityControlPlan plan, decimal quantity)
    {
        var units = Math.Max(1, (int)Math.Ceiling(quantity));
        switch (plan.SamplingMethod)
        {
            case QualityInspectionVocabulary.PeriodicEveryN:
                var every = Math.Max(1, plan.SamplingEveryN ?? 1);
                return ((units + every - 1) / every, null, null);
            case QualityInspectionVocabulary.Aql:
                var sample = AqlSamplingPlan.Plan(units, plan.Aql.GetValueOrDefault(), plan.InspectionLevel);
                return (sample.SampleSize, sample.Accept, sample.Reject);
            default:
                return (units, null, null);
        }
    }

    private async Task<IReadOnlyList<QualityInspection>> OpenCoreAsync(IReadOnlyList<(QualityControlPlan Plan, TriggerInspectionCommand Request)> work, CancellationToken cancellationToken)
    {
        if (work.Count == 0)
        {
            return [];
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "QI-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var numbered = await inspections.ListAsync(i => i.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var used = numbered.Select(i => i.Number).ToList();
        var opened = new List<QualityInspection>(work.Count);
        foreach (var (plan, request) in work)
        {
            var existing = await ExistingAsync(plan.Id, request, cancellationToken).ConfigureAwait(false);
            if (existing is not null)
            {
                opened.Add(existing);
                continue;
            }

            var inspection = await BuildAsync(plan, request, cancellationToken).ConfigureAwait(false);
            inspection.Number = ReturnsNumbering.Following(stem, used);
            used.Add(inspection.Number);
            await inspections.AddAsync(inspection, cancellationToken).ConfigureAwait(false);
            await holds.HoldLotAsync(inspection, cancellationToken).ConfigureAwait(false);
            await book.AuditAsync("QI_INSPECTION_OPENED", inspection, cancellationToken).ConfigureAwait(false);
            opened.Add(inspection);
        }

        return opened;
    }

    private async Task<QualityInspection?> ExistingAsync(Guid planId, TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        if (request.SourceType.Value is not { } sourceType || request.SourceId.Value is not { } sourceId)
        {
            return null;
        }

        var lotCode = request.LotCode.Value;
        var found = await inspections.ListAsync(
            i => i.ControlPlanId == planId && i.SourceType == sourceType && i.SourceId == sourceId && i.Status != QualityInspectionVocabulary.Cancelled,
            cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault(i => string.Equals(i.LotCode, lotCode, StringComparison.Ordinal));
    }

    private async Task<QualityInspection> BuildAsync(QualityControlPlan plan, TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        var quantity = request.Quantity.Value!.Value;
        var productId = request.ProductId.Value ?? plan.ProductId;
        var lotCode = request.LotCode.Value;
        var lotId = request.LotId.Value;
        if (lotId is null && lotCode is not null)
        {
            var lot = await lots.ListAsync(x => x.LotNumber == lotCode && (productId == null || x.ProductId == productId), cancellationToken).ConfigureAwait(false);
            lotId = lot.Count == 1 ? lot[0].Id : null;
        }

        var (size, accept, reject) = Sampling(plan, quantity);
        var inspection = new QualityInspection
        {
            ControlPlanId = plan.Id,
            PlanVersion = plan.Version,
            TriggerStage = plan.TriggerStage,
            SourceType = request.SourceType.Value,
            SourceId = request.SourceId.Value,
            SourceReference = request.SourceReference.Value,
            ProductId = productId,
            LotId = lotId,
            LotCode = lotCode,
            SerialNumber = request.SerialNumber.Value,
            SupplierId = request.SupplierId.Value,
            CustomerId = request.CustomerId.Value,
            InspectorId = request.InspectorId.Value,
            LotQuantity = quantity,
            SampleSize = size,
            AcceptNumber = accept,
            RejectNumber = reject,
            BlocksRelease = plan.IsMandatory,
        };
        inspection.EnsureIdentity();
        return inspection;
    }
}
