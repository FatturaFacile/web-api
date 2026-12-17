// <copyright file="CreateCmmsPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="CreateCmmsPlanCommand"/>.</summary>
/// <param name="assets">The asset reader.</param>
/// <param name="writer">The plan writer.</param>
/// <param name="book">The plan reader.</param>
/// <param name="plans">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCmmsPlanCommandHandler(CmmsAssetBook assets, CmmsPlanWriter writer, CmmsPlanBook book, IRepository<MaintenancePlan> plans, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCmmsPlanCommand, CmmsPlanDto>
{
    /// <inheritdoc/>
    public Task<CmmsPlanDto> Handle(CreateCmmsPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsPlanDto> HandleCoreAsync(CreateCmmsPlanCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.RequireAsync(request.AssetId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var plan = new MaintenancePlan { AssetId = asset.Id, MaintenanceType = "preventive" };
        plan.EnsureIdentity();
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        await writer.ApplyAsync(plan, new CmmsPlanDetail { PlanId = plan.Id }, request, isNew: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
