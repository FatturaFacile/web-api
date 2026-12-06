// <copyright file="RecordSupplierEvaluationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Records a formal evaluation (Laravel "SupplierEvaluationController::store"): the rating and the approved vendor flag of the
/// supplier follow the evaluation.
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="recorder">The evaluation recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSupplierEvaluationCommandHandler(SupplierAccess access, SupplierEvaluationRecorder recorder, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordSupplierEvaluationCommand, SupplierEvaluationDto>
{
    /// <inheritdoc />
    public Task<SupplierEvaluationDto> Handle(RecordSupplierEvaluationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SupplierEvaluationDraft Draft(SupplierEvaluationInput input) => new(
        new ProcurementPeriod(ProcurementInputs.LooseDay(input.EvaluationPeriodStart.Value)!.Value, ProcurementInputs.LooseDay(input.EvaluationPeriodEnd.Value)!.Value),
        input.OnTimeDeliveryRate.Value!.Value,
        input.QualityAcceptanceRate.Value!.Value,
        input.PriceCompetitivenessScore.Value!.Value,
        ProcurementInputs.Text(input.OverallRating.Value)!,
        input.IsApprovedVendor.Value!.Value,
        ProcurementInputs.Text(input.Comments.Value));

    private async Task<SupplierEvaluationDto> HandleCoreAsync(RecordSupplierEvaluationCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var evaluation = await recorder.RecordAsync(supplier, Draft(request.Input), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierEvaluationPresenter.Map(evaluation);
    }
}
