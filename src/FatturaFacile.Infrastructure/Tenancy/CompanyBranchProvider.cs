// <copyright file="CompanyBranchProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.Infrastructure.Tenancy;

/// <summary>
/// Scoped, mutable <see cref="ICompanyBranchProvider"/>.
/// </summary>
public sealed class CompanyBranchProvider : ICompanyBranchProvider
{
    /// <inheritdoc/>
    public Guid? ActiveCompanyId { get; private set; }

    /// <inheritdoc/>
    public IReadOnlyList<Guid>? AllowedCompanyIds { get; private set; }

    /// <inheritdoc/>
    public BranchScope Branches { get; private set; } = BranchScope.Unrestricted;

    /// <inheritdoc/>
    public void SetCompanyScope(Guid? activeCompanyId, IReadOnlyList<Guid>? allowedCompanyIds)
    {
        ActiveCompanyId = activeCompanyId;
        AllowedCompanyIds = allowedCompanyIds;
    }

    /// <inheritdoc/>
    public void SetBranchScope(BranchScope scope)
    {
        ArgumentNullException.ThrowIfNull(scope);
        Branches = scope;
    }
}
