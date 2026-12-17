// <copyright file="RecordInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Evaluates the measured values against the plan; a failed inspection raises a non-conformance.</summary>
/// <param name="plans">The plans.</param>
/// <param name="characteristics">The characteristics.</param>
/// <param name="orders">The production orders.</param>
/// <param name="operations">The operations.</param>
/// <param name="movements">The manufacturing movements.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="nonConformances">The non-conformances.</param>
/// <param name="reader">The view builder.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RecordInspectionCommandHandler(
    IRepository<ManufacturingQualityPlan> plans,
    IRepository<ManufacturingQualityCharacteristic> characteristics,
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<ManufacturingQualityInspection> inspections,
    IRepository<ManufacturingNonConformance> nonConformances,
    InspectionReader reader,
    IMapper mapper,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordInspectionCommand, ProductionInspectionDto>
{
    /// <inheritdoc/>
    public Task<ProductionInspectionDto> Handle(RecordInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionInspectionDto> HandleCoreAsync(RecordInspectionCommand request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.QualityPlanId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var order = request.ProductionOrderId.Value is { } orderId
            ? await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            : null;
        await CheckReferencesAsync(request, order, cancellationToken).ConfigureAwait(false);
        var results = await EvaluateAsync(plan.Id, request.CharacteristicResults.Value ?? [], cancellationToken).ConfigureAwait(false);
        var defects = (request.DefectCount.Value ?? 0) + results.Count(r => !r.IsConforming);
        var critical = results.Exists(r => !r.IsConforming && r.IsCritical);
        var failed = critical || defects > plan.AcceptanceDefectLimit;
        var inspected = ProductionAmounts.Quantity(request.QuantityInspected.Value ?? 0m);
        var rejected = ProductionAmounts.Quantity(request.QuantityRejected.Value ?? (failed ? inspected : 0m));
        if (rejected > inspected)
        {
            throw ShopControlErrors.RejectedOverInspected();
        }

        var inspection = new ManufacturingQualityInspection
        {
            InspectionNumber = ProductionAmounts.Number("QI", clock.UtcNow),
            QualityPlanId = plan.Id,
            InspectionPoint = request.InspectionPoint.Value!,
            ProductionOrderId = order?.Id,
            ProductionOrderOperationId = request.ProductionOrderOperationId.Value,
            MaterialMovementId = request.MaterialMovementId.Value,
            ItemId = order?.ItemId ?? plan.ItemId,
            InspectorId = currentUser.UserId,
            SampleSize = request.SampleSize.Value ?? 1,
            DefectCount = defects,
            QuantityInspected = inspected,
            QuantityAccepted = inspected - rejected,
            QuantityRejected = rejected,
            Status = failed ? "failed" : "passed",
            InspectedAt = clock.UtcNow,
            Notes = request.Notes.Value,
            CharacteristicResults = InspectionReader.Write(results),
        };
        await inspections.AddAsync(inspection, cancellationToken).ConfigureAwait(false);
        var raised = new List<ProductionNonConformanceDto>();
        ManufacturingNonConformance? nonConformance = null;
        if (failed)
        {
            nonConformance = Raise(inspection, plan, critical);
            await nonConformances.AddAsync(nonConformance, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (nonConformance is not null)
        {
            raised.Add(mapper.Map<ProductionNonConformanceDto>(nonConformance));
        }

        return reader.Describe(inspection) with { NonConformances = raised };
    }

    private async Task CheckReferencesAsync(RecordInspectionCommand request, ManufacturingProductionOrder? order, CancellationToken cancellationToken)
    {
        var orderId = order?.Id;
        if (request.ProductionOrderOperationId.Value is { } operationId
            && !await operations.AnyAsync(o => o.Id == operationId && o.ProductionOrderId == orderId, cancellationToken).ConfigureAwait(false))
        {
            throw ShopControlErrors.ForeignOperation();
        }

        if (request.MaterialMovementId.Value is { } movementId
            && !await movements.AnyAsync(m => m.Id == movementId && m.ProductionOrderId == orderId && m.MovementType == ProductionMaterialMovement.Receipt, cancellationToken).ConfigureAwait(false))
        {
            throw ShopControlErrors.ForeignReceipt();
        }
    }

    private async Task<List<InspectionResultDto>> EvaluateAsync(Guid planId, IReadOnlyList<InspectionResultInput> sent, CancellationToken cancellationToken)
    {
        var known = (await characteristics.ListAsync(c => c.QualityPlanId == planId, cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var results = new List<InspectionResultDto>();
        foreach (var row in sent)
        {
            if (!known.TryGetValue(row.CharacteristicId.Value!.Value, out var characteristic))
            {
                throw ShopControlErrors.ForeignCharacteristic();
            }

            var measured = row.MeasuredValue.Value!.Value;
            results.Add(new InspectionResultDto
            {
                CharacteristicId = characteristic.Id,
                CharacteristicName = characteristic.CharacteristicName,
                MeasuredValue = MasterDataRules.Round(measured),
                MinTolerance = characteristic.MinTolerance,
                MaxTolerance = characteristic.MaxTolerance,
                IsCritical = characteristic.IsCritical,
                IsConforming = characteristic.IsWithinTolerance(measured),
            });
        }

        return results;
    }

    private ManufacturingNonConformance Raise(ManufacturingQualityInspection inspection, ManufacturingQualityPlan plan, bool critical) => new()
    {
        NcNumber = ProductionAmounts.Number("NC", clock.UtcNow),
        QualityInspectionId = inspection.Id,
        ProductionOrderId = inspection.ProductionOrderId,
        ProductionOrderOperationId = inspection.ProductionOrderOperationId,
        ItemId = inspection.ItemId,
        Severity = critical ? "critical" : "major",
        DefectType = critical ? "critical_characteristic_out_of_tolerance" : "defects_above_limit",
        Description = string.Create(CultureInfo.InvariantCulture, $"Inspection {inspection.InspectionNumber} failed: {inspection.DefectCount} defect(s), limit {plan.AcceptanceDefectLimit}."),
        Quantity = inspection.QuantityRejected,
        ReportedBy = currentUser.UserId,
    };
}
