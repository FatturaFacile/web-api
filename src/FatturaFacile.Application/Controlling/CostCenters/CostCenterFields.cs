// <copyright file="CostCenterFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>The fields shared by the creation and the change of a cost center (Laravel "CostCenterRequest").</summary>
public abstract record CostCenterFields
{
    /// <summary>Gets the parent cost center.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the code (up to 40 characters, unique in the tenant).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the type: production, commercial, administrative, auxiliary_service or profit_center.</summary>
    public Optional<string?> CenterType { get; init; }

    /// <summary>Gets the user who answers for the cost center.</summary>
    public Optional<Guid?> ResponsibleUserId { get; init; }

    /// <summary>Gets a value indicating whether the cost center is in use.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the first day the cost center is valid.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day the cost center is valid.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
