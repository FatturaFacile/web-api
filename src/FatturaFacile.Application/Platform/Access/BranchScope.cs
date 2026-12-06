// <copyright file="BranchScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// The branches an operation works on (Laravel "ActiveBranchContext").
/// </summary>
/// <param name="BranchIds">The branches the data is narrowed to, or <see langword="null"/> when not narrowed (consolidated view).</param>
/// <param name="AccessibleBranchIds">The branches the user may work in, or <see langword="null"/> when every branch.</param>
/// <param name="DefaultBranchId">The branch new documents are filed under, when any.</param>
public sealed record BranchScope(IReadOnlyList<Guid>? BranchIds, IReadOnlyList<Guid>? AccessibleBranchIds, Guid? DefaultBranchId)
{
    /// <summary>
    /// Gets the scope that does not restrict any branch.
    /// </summary>
    public static BranchScope Unrestricted { get; } = new(BranchIds: null, AccessibleBranchIds: null, DefaultBranchId: null);

    /// <summary>
    /// Determines whether the user may work on a branch, whatever the active branch.
    /// </summary>
    /// <param name="branchId">The branch.</param>
    /// <returns><see langword="true"/> when the branch is accessible.</returns>
    public bool CanAccess(Guid branchId) => AccessibleBranchIds?.Contains(branchId) != false;
}
