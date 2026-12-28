// <copyright file="BranchAssignmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>One assignment of the replacement list.</summary>
/// <param name="BranchId">The branch, or <see langword="null"/> to only grant the view of all branches.</param>
/// <param name="IsDefaultBranch">Whether it is the default branch.</param>
/// <param name="CanViewAllBranches">Whether the user sees every branch.</param>
public sealed record BranchAssignmentInput(Guid? BranchId, bool IsDefaultBranch, bool CanViewAllBranches);
