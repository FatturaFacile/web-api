// <copyright file="BranchPnlRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The figures of a branch; without branch, those of the documents that belong to none.</summary>
public sealed record BranchPnlRowDto : BranchPnlFiguresDto
{
    /// <summary>Initializes a new instance of the <see cref="BranchPnlRowDto"/> class.</summary>
    /// <param name="figures">The figures.</param>
    /// <param name="branchId">The branch.</param>
    /// <param name="branchCode">The branch code.</param>
    /// <param name="name">The branch name.</param>
    public BranchPnlRowDto(BranchPnlFiguresDto figures, Guid? branchId, string? branchCode, string? name)
        : base(figures)
    {
        BranchId = branchId;
        BranchCode = branchCode;
        Name = name;
    }

    /// <summary>Gets the branch.</summary>
    public Guid? BranchId { get; }

    /// <summary>Gets the branch code.</summary>
    public string? BranchCode { get; }

    /// <summary>Gets the branch name.</summary>
    public string? Name { get; }
}
