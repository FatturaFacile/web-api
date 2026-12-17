// <copyright file="CreateQmcPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Handles <see cref="CreateQmcPlanCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="extensions">The extensions.</param>
/// <param name="writer">The writer.</param>
/// <param name="book">The plan book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateQmcPlanCommandHandler(IRepository<MaintenancePlan> plans, IRepository<QmcPlanExtension> extensions, QmcPlanWriter writer, QmcPlanBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateQmcPlanCommand, QmcMaintenancePlanDto>
{
    /// <inheritdoc/>
    public Task<QmcMaintenancePlanDto> Handle(CreateQmcPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcMaintenancePlanDto> HandleCoreAsync(CreateQmcPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = new MaintenancePlan
        {
            PlanCode = string.IsNullOrWhiteSpace(request.PlanCode.Value) ? AssetNumbering.Random("MPLAN") : request.PlanCode.Value,
        };
        var extension = new QmcPlanExtension { PlanId = plan.Id };
        await writer.FillAsync(plan, extension, request, creating: true, cancellationToken).ConfigureAwait(false);
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        await extensions.AddAsync(extension, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
