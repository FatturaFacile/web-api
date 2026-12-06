// <copyright file="ComputeSupplierEvaluationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Computes the figures of a period and records them as an evaluation (Laravel "SupplierPerformanceService::evaluate"): a
/// figure without data counts as 100, the rating falls back to A and the supplier keeps its approved vendor flag.
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="calculator">The performance calculator.</param>
/// <param name="recorder">The evaluation recorder.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ComputeSupplierEvaluationCommandHandler(SupplierAccess access, SupplierPerformanceCalculator calculator, SupplierEvaluationRecorder recorder, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<ComputeSupplierEvaluationCommand, ComputedEvaluationDto>
{
    /// <inheritdoc />
    public Task<ComputedEvaluationDto> Handle(ComputeSupplierEvaluationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComputedEvaluationDto> HandleCoreAsync(ComputeSupplierEvaluationCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var period = ProcurementPeriod.Resolve(request.Input, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        if (period.To < period.From)
        {
            throw RequestValidationException.ForField("to", "The to field must be a date after or equal to from.");
        }

        var metrics = await calculator.MetricsAsync(supplier, period, cancellationToken).ConfigureAwait(false);
        var draft = new SupplierEvaluationDraft(
            period,
            metrics.OnTimeDeliveryRate ?? ProcurementLimits.MaxPercent,
            metrics.QualityAcceptanceRate ?? ProcurementLimits.MaxPercent,
            metrics.PriceCompetitivenessScore ?? ProcurementLimits.MaxPercent,
            metrics.OverallRating ?? SupplierRatings.A,
            supplier.IsApprovedVendor,
            ProcurementInputs.Text(request.Input.Comments.Value));
        var evaluation = await recorder.RecordAsync(supplier, draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierEvaluationPresenter.MapComputed(evaluation, period);
    }
}
