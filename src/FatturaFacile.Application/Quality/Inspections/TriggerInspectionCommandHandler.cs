// <copyright file="TriggerInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="TriggerInspectionCommand"/>: one inspection per plan and source; existing ones are returned.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="holds">The lot quarantine.</param>
/// <param name="planBook">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="products">The products.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="references">The reference checks.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TriggerInspectionCommandHandler(
    InspectionBook book,
    InspectionLotHolds holds,
    ControlPlanBook planBook,
    IRepository<QualityControlPlan> plans,
    IRepository<QualityInspection> inspections,
    IRepository<CatalogProduct> products,
    IRepository<StockLot> lots,
    NonconformityReferences references,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<TriggerInspectionCommand, IReadOnlyList<InspectionDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<InspectionDto>> Handle(TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FieldRuleViolationException Refusal(QualityControlPlan plan) =>
        plan.IsActive ? InspectionErrors.PlanStageMismatch() : InspectionErrors.PlanInactive();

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

    private async Task<IReadOnlyList<InspectionDto>> HandleCoreAsync(TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        await CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var applicable = await ApplicableAsync(request, cancellationToken).ConfigureAwait(false);

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "QI-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var numbered = await inspections.ListAsync(i => i.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var used = numbered.Select(i => i.Number).ToList();

        var opened = new List<InspectionDto>(applicable.Count);
        foreach (var plan in applicable)
        {
            var existing = await ExistingAsync(plan.Id, request, cancellationToken).ConfigureAwait(false);
            if (existing is not null)
            {
                opened.Add(book.Describe(existing));
                continue;
            }

            var inspection = await BuildAsync(plan, request, cancellationToken).ConfigureAwait(false);
            inspection.Number = ReturnsNumbering.Following(stem, used);
            used.Add(inspection.Number);
            await inspections.AddAsync(inspection, cancellationToken).ConfigureAwait(false);
            await holds.HoldLotAsync(inspection, cancellationToken).ConfigureAwait(false);
            await book.AuditAsync("QI_INSPECTION_OPENED", inspection, cancellationToken).ConfigureAwait(false);
            opened.Add(book.Describe(inspection));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return opened;
    }

    private async Task CheckReferencesAsync(TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();
        if (request.ProductId.Value is { } productId && !await products.AnyAsync(x => x.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
        }

        if (request.LotId.Value is { } lotId && !await lots.AnyAsync(x => x.Id == lotId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "lot_id", "The selected lot id is invalid.");
        }

        await references.CheckContactAsync(failures, request.SupplierId.Value, cancellationToken).ConfigureAwait(false);
        await references.CheckContactAsync(failures, request.CustomerId.Value, cancellationToken).ConfigureAwait(false);
        await references.CheckMemberAsync(failures, "inspector_id", request.InspectorId.Value, cancellationToken).ConfigureAwait(false);
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }
    }

    private async Task<IReadOnlyList<QualityControlPlan>> ApplicableAsync(TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        var stage = request.TriggerStage.Value;
        if (request.ControlPlanId.Value is { } planId)
        {
            var plan = await planBook.RequireAsync(planId, cancellationToken).ConfigureAwait(false);
            return plan.IsActive && string.Equals(plan.TriggerStage, stage, StringComparison.Ordinal)
                ? [plan]
                : throw Refusal(plan);
        }

        if (request.ProductId.Value is not { } productId)
        {
            throw InspectionErrors.NoApplicablePlan();
        }

        var candidates = await plans.ListAsync(x => x.TriggerStage == stage && x.IsActive, cancellationToken).ConfigureAwait(false);
        List<QualityControlPlan> own = [.. candidates.Where(x => x.ProductId == productId)];
        if (own.Count == 0)
        {
            var product = await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false);
            own = [.. candidates.Where(x => x.ProductId is null && x.ProductCategoryId is not null && x.ProductCategoryId == product?.CategoryId)];
        }

        return own.Count > 0 ? [.. own.OrderBy(x => x.Code, StringComparer.Ordinal)] : throw InspectionErrors.NoApplicablePlan();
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
