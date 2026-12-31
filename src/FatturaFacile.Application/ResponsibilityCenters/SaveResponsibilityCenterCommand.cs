// <copyright file="SaveResponsibilityCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Creates a center, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveResponsibilityCenterCommand : ICommand<ResponsibilityCenterDto>, ITransactionalRequest
{
    /// <summary>Gets the center to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the parent.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the company.</summary>
    public Optional<Guid?> CompanyId { get; init; }

    /// <summary>Gets the linked cost center.</summary>
    public Optional<Guid?> AnalyticalCostCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> CenterType { get; init; }

    /// <summary>Gets the managing user.</summary>
    public Optional<Guid?> ManagerUserId { get; init; }

    /// <summary>Gets the manager name.</summary>
    public Optional<string?> ManagerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the invested capital.</summary>
    public Optional<decimal?> InvestedCapital { get; init; }

    /// <summary>Gets the pricing rule.</summary>
    public Optional<string?> InternalTransferPricingRule { get; init; }

    /// <summary>Gets the internal mark-up.</summary>
    public Optional<decimal?> InternalMarkupPct { get; init; }

    /// <summary>Gets whether the center is in use.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the first valid day.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last valid day.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
