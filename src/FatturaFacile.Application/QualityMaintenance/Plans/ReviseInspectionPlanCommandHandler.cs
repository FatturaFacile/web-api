// <copyright file="ReviseInspectionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="ReviseInspectionPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="journal">The audit ledger of the quality module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReviseInspectionPlanCommandHandler(InspectionPlanBook book, IRepository<QmcInspectionPlan> plans, NonconformityJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<ReviseInspectionPlanCommand, InspectionPlanDto>
{
    /// <inheritdoc/>
    public Task<InspectionPlanDto> Handle(ReviseInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionPlanDto> HandleCoreAsync(ReviseInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        var current = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(current.Status, QmcVocabulary.Active, StringComparison.Ordinal))
        {
            throw QmcErrors.PlanNotActive("status", current.Status);
        }

        var latest = (await plans.ListAsync(x => x.Code == current.Code, cancellationToken).ConfigureAwait(false)).Max(x => x.Revision);
        var items = request.Items.Value
            ?? InspectionPlanBook.Copy(await book.ItemsAsync(current.Id, cancellationToken).ConfigureAwait(false));
        var revision = new QmcInspectionPlan
        {
            Code = current.Code,
            Name = current.Name,
            Scope = current.Scope,
            ItemId = current.ItemId,
            ItemCategory = current.ItemCategory,
            ProductionOrderId = current.ProductionOrderId,
            ProductionOrderReference = current.ProductionOrderReference,
            Standards = current.Standards,
            SamplingMethod = current.SamplingMethod,
            AqlLevel = current.AqlLevel,
            SampleSize = current.SampleSize,
            Description = current.Description,
            IsActive = current.IsActive,
            Revision = latest + 1,
            Status = QmcVocabulary.Active,
            PreviousRevisionId = current.Id,
        };
        InspectionPlanBook.Apply(revision, request);
        await plans.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        await book.AddItemsAsync(revision.Id, items, cancellationToken).ConfigureAwait(false);
        current.Status = QmcVocabulary.Obsolete;
        plans.Update(current);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = revision.Code, ["from"] = current.Revision, ["to"] = revision.Revision };
        await journal.AuditAsync("QMC_INSPECTION_PLAN_REVISED", nameof(QmcInspectionPlan), revision.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
