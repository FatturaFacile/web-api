// <copyright file="CreateQualityPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Handles <see cref="CreateQualityPlanCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="characteristics">The characteristics.</param>
/// <param name="reader">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateQualityPlanCommandHandler(
    IRepository<ManufacturingQualityPlan> plans,
    IRepository<ManufacturingQualityCharacteristic> characteristics,
    QualityPlanReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateQualityPlanCommand, ProductionQualityPlanDto>
{
    /// <inheritdoc/>
    public Task<ProductionQualityPlanDto> Handle(CreateQualityPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? Round(decimal? value) => value is { } number ? MasterDataRules.Round(number) : null;

    private async Task<ProductionQualityPlanDto> HandleCoreAsync(CreateQualityPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = new ManufacturingQualityPlan
        {
            PlanCode = request.PlanCode.Value!,
            Name = request.Name.Value!,
            InspectionType = request.InspectionType.Value!,
            ItemId = request.MfgItemId.Value,
            Description = request.Description.Value,
            AcceptanceDefectLimit = request.AcceptanceDefectLimit.Value ?? 0,
            IsActive = request.IsActive.Value ?? true,
        };
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        var position = 0;
        foreach (var row in request.Characteristics.Value ?? [])
        {
            await characteristics.AddAsync(
                new ManufacturingQualityCharacteristic
                {
                    QualityPlanId = plan.Id,
                    Position = position++,
                    CharacteristicName = row.CharacteristicName.Value!,
                    TargetValue = Round(row.TargetValue.Value),
                    MinTolerance = Round(row.MinTolerance.Value),
                    MaxTolerance = Round(row.MaxTolerance.Value),
                    Uom = row.Uom.Value ?? "MM",
                    InspectionMethod = row.InspectionMethod.Value,
                    IsCritical = row.IsCritical.Value ?? false,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.DescribeAllAsync([plan], cancellationToken).ConfigureAwait(false))[0];
    }
}
