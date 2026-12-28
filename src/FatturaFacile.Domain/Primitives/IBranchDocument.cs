// <copyright file="IBranchDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>A commercial or accounting document that is filed under a branch (Mod 185).</summary>
public interface IBranchDocument
{
    /// <summary>Gets the branch, or <see langword="null"/> when the document belongs to none.</summary>
    public Guid? BranchId { get; }

    /// <summary>Files the document under a branch.</summary>
    /// <param name="branchId">The branch, or <see langword="null"/>.</param>
    public void AssignBranch(Guid? branchId);
}
