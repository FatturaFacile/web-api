// <copyright file="CreateInspectionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="CreateInspectionPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="journal">The audit ledger of the quality module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateInspectionPlanCommandHandler(InspectionPlanBook book, IRepository<QmcInspectionPlan> plans, NonconformityJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<CreateInspectionPlanCommand, InspectionPlanDto>
{
    /// <inheritdoc/>
    public Task<InspectionPlanDto> Handle(CreateInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionPlanDto> HandleCoreAsync(CreateInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code!;
        if (await plans.AnyAsync(x => x.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw QmcErrors.PlanCodeExists();
        }

        var plan = new QmcInspectionPlan { Code = code };
        InspectionPlanBook.Apply(plan, request);
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        await book.AddItemsAsync(plan.Id, request.Items.Value!, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = plan.Code, ["revision"] = plan.Revision };
        await journal.AuditAsync("QMC_INSPECTION_PLAN_CREATED", nameof(QmcInspectionPlan), plan.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
