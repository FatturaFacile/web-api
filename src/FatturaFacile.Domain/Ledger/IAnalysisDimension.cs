// <copyright file="IAnalysisDimension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An analysis dimension of the journal lines: a cost center or a profit center, a coded and named record that can be deactivated.
/// </summary>
public interface IAnalysisDimension : IEntity, ITenantEntity
{
    /// <summary>
    /// Gets the code, unique among the live dimensions of the same kind in the tenant.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets a value indicating whether the dimension can still be used.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// Changes the fields that are not <see langword="null"/>.
    /// </summary>
    /// <param name="code">The new code.</param>
    /// <param name="name">The new name.</param>
    /// <param name="isActive">The new active flag.</param>
    public void Apply(string? code, string? name, bool? isActive);
}
