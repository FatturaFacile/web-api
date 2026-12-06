// <copyright file="ICompanyBranchProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// The active company and branch scope of the current operation (Laravel "CompanyContext" and "ActiveBranchContext").
/// It drives the company query filter, the company stamping and the branch narrowing of the lists.
/// </summary>
public interface ICompanyBranchProvider
{
    /// <summary>
    /// Gets the active company, or <see langword="null"/> when no company is active.
    /// </summary>
    public Guid? ActiveCompanyId { get; }

    /// <summary>
    /// Gets the companies the caller is limited to, or <see langword="null"/> when not limited.
    /// </summary>
    public IReadOnlyList<Guid>? AllowedCompanyIds { get; }

    /// <summary>
    /// Gets the branch scope of the operation.
    /// </summary>
    public BranchScope Branches { get; }

    /// <summary>
    /// Sets the company scope.
    /// </summary>
    /// <param name="activeCompanyId">The active company, or <see langword="null"/>.</param>
    /// <param name="allowedCompanyIds">The companies the caller is limited to, or <see langword="null"/>.</param>
    public void SetCompanyScope(Guid? activeCompanyId, IReadOnlyList<Guid>? allowedCompanyIds);

    /// <summary>
    /// Sets the branch scope.
    /// </summary>
    /// <param name="scope">The resolved branch scope.</param>
    public void SetBranchScope(BranchScope scope);
}
