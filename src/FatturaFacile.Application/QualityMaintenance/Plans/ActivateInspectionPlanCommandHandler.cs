// <copyright file="ActivateInspectionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="ActivateInspectionPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="journal">The audit ledger of the quality module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActivateInspectionPlanCommandHandler(InspectionPlanBook book, IRepository<QmcInspectionPlan> plans, NonconformityJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<ActivateInspectionPlanCommand, InspectionPlanDto>
{
    /// <inheritdoc/>
    public Task<InspectionPlanDto> Handle(ActivateInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionPlanDto> HandleCoreAsync(ActivateInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(plan.Status, QmcVocabulary.Draft, StringComparison.Ordinal))
        {
            throw QmcErrors.PlanNotDraft(plan.Status);
        }

        if ((await book.ItemsAsync(plan.Id, cancellationToken).ConfigureAwait(false)).Count == 0)
        {
            throw QmcErrors.PlanWithoutItems();
        }

        var previous = await plans.ListAsync(x => x.Code == plan.Code && x.Status == QmcVocabulary.Active, cancellationToken).ConfigureAwait(false);
        foreach (var other in previous)
        {
            other.Status = QmcVocabulary.Obsolete;
            plans.Update(other);
        }

        plan.Status = QmcVocabulary.Active;
        plans.Update(plan);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = plan.Code, ["revision"] = plan.Revision };
        await journal.AuditAsync("QMC_INSPECTION_PLAN_ACTIVATED", nameof(QmcInspectionPlan), plan.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
