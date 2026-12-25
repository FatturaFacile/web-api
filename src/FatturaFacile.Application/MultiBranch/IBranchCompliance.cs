// <copyright file="IBranchCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The rules of a branch in one fiscal jurisdiction.</summary>
public interface IBranchCompliance
{
    /// <summary>Gets the first broken registry rule, when any.</summary>
    /// <param name="branch">The branch.</param>
    /// <returns>The issue, or <see langword="null"/> when the branch complies.</returns>
    public BranchIssue? Validate(Branch branch);

    /// <summary>Gets the header, footer, language and payment details printed on the documents of the branch.</summary>
    /// <param name="branch">The branch.</param>
    /// <returns>The letterhead.</returns>
    public BranchLetterheadDto Letterhead(Branch branch);
}
