// <copyright file="SupplierEvaluationRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Records a supplier evaluation and applies its outcome to the supplier (Laravel "SupplierEvaluationService::recordEvaluation"):
/// the rating and the approved vendor flag of the supplier follow the evaluation. Shared by the formal evaluation and the
/// computed one.
/// </summary>
/// <param name="evaluations">The supplier evaluations.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class SupplierEvaluationRecorder(IRepository<SupplierEvaluation> evaluations, ITenantProvider tenants, ICurrentUserService currentUser)
{
    /// <summary>
    /// Adds an evaluation and updates the supplier; the changes are saved by the caller.
    /// </summary>
    /// <param name="supplier">The tracked supplier.</param>
    /// <param name="draft">The figures of the evaluation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new evaluation.</returns>
    /// <exception cref="ForbiddenAccessException">The request has no signed-in user.</exception>
    public Task<SupplierEvaluation> RecordAsync(Supplier supplier, SupplierEvaluationDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(draft);
        return RecordCoreAsync(supplier, draft, cancellationToken);
    }

    private async Task<SupplierEvaluation> RecordCoreAsync(Supplier supplier, SupplierEvaluationDraft draft, CancellationToken cancellationToken)
    {
        var evaluator = currentUser.UserId ?? throw new ForbiddenAccessException();
        var evaluation = new SupplierEvaluation(supplier.Id, evaluator, draft.Period.From, draft.Period.To);
        evaluation.AssignTenant(tenants.TenantId);
        evaluation.AssignCompany(supplier.CompanyId);
        evaluation.Conclude(draft.OnTimeDeliveryRate, draft.QualityAcceptanceRate, draft.PriceCompetitivenessScore, draft.OverallRating, draft.IsApprovedVendor, draft.Comments);
        await evaluations.AddAsync(evaluation, cancellationToken).ConfigureAwait(false);
        supplier.ApplyEvaluation(draft.OverallRating, draft.IsApprovedVendor);
        return evaluation;
    }
}
