// <copyright file="TriggerInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="TriggerInspectionCommand"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="opener">The inspection opener.</param>
/// <param name="planBook">The control plan book.</param>
/// <param name="products">The products.</param>
/// <param name="lots">The lots.</param>
/// <param name="references">The tenant references.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TriggerInspectionCommandHandler(
    InspectionBook book,
    InspectionOpener opener,
    ControlPlanBook planBook,
    IRepository<CatalogProduct> products,
    IRepository<StockLot> lots,
    NonconformityReferences references,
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

    private async Task<IReadOnlyList<InspectionDto>> HandleCoreAsync(TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        await CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var applicable = await ApplicableAsync(request, cancellationToken).ConfigureAwait(false);
        var opened = await opener.OpenAsync([.. applicable.Select(plan => (plan, request))], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. opened.Select(book.Describe)];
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
            throw InspectionErrors.InvalidReferences(failures);
        }
    }

    private async Task<IReadOnlyList<QualityControlPlan>> ApplicableAsync(TriggerInspectionCommand request, CancellationToken cancellationToken)
    {
        var stage = request.TriggerStage.Value!;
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

        var own = await opener.ApplicableAsync(stage, productId, cancellationToken).ConfigureAwait(false);
        return own.Count > 0 ? own : throw InspectionErrors.NoApplicablePlan();
    }
}
