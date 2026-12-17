// <copyright file="CreateQualityPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Creates an inspection plan.</summary>
public sealed record CreateQualityPlanCommand : ICommand<ProductionQualityPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> PlanCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the inspection type.</summary>
    public Optional<string?> InspectionType { get; init; }

    /// <summary>Gets the item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the defects still accepted.</summary>
    public Optional<int?> AcceptanceDefectLimit { get; init; }

    /// <summary>Gets a value indicating whether the plan is in use.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the characteristics.</summary>
    public Optional<IReadOnlyList<QualityCharacteristicInput>?> Characteristics { get; init; }
}
