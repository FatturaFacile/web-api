// <copyright file="DepartmentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>The writable values of a department.</summary>
public abstract record DepartmentFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the parent department.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the business unit.</summary>
    public Optional<Guid?> BusinessUnitId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the manager.</summary>
    public Optional<Guid?> ManagerEmployeeId { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }
}
