// <copyright file="UpdateQmcPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Handles <see cref="UpdateQmcPlanCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="extensions">The extensions.</param>
/// <param name="writer">The writer.</param>
/// <param name="book">The plan book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateQmcPlanCommandHandler(IRepository<MaintenancePlan> plans, IRepository<QmcPlanExtension> extensions, QmcPlanWriter writer, QmcPlanBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateQmcPlanCommand, QmcMaintenancePlanDto>
{
    /// <inheritdoc/>
    public Task<QmcMaintenancePlanDto> Handle(UpdateQmcPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcMaintenancePlanDto> HandleCoreAsync(UpdateQmcPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.MaintenancePlanNotFound();
        var extension = await book.ExtensionAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        var isNew = extension is null;
        extension ??= new QmcPlanExtension
        {
            PlanId = plan.Id,
            RecurrenceUnit = QmcPlantVocabulary.CustomUnit,
            RecurrenceInterval = Math.Max(1, plan.FrequencyDays),
        };
        await writer.FillAsync(plan, extension, request, creating: false, cancellationToken).ConfigureAwait(false);
        plans.Update(plan);
        if (isNew)
        {
            await extensions.AddAsync(extension, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            extensions.Update(extension);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
