// <copyright file="BranchContextDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The branch context of the signed-in user.</summary>
/// <param name="Branches">The active branches the user may work in.</param>
/// <param name="DefaultBranchId">The default branch of the user, when any.</param>
/// <param name="CanViewAllBranches">Whether the consolidated view is allowed.</param>
/// <param name="ActiveBranchId">The branch requested by the "X-Active-Branch-Id" header, when any.</param>
/// <param name="ScopingInUse">Whether the tenant assigns users to branches.</param>
public sealed record BranchContextDto(
    IReadOnlyList<BranchContextBranchDto> Branches,
    Guid? DefaultBranchId,
    bool CanViewAllBranches,
    Guid? ActiveBranchId,
    bool ScopingInUse);
