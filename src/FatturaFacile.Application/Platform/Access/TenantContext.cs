// <copyright file="TenantContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// The validated tenant context of a request.
/// </summary>
/// <param name="Tenant">The active tenant.</param>
/// <param name="Membership">The membership of the user in the tenant.</param>
/// <param name="ActiveCompanyId">The active company, when any.</param>
/// <param name="Branches">The branch scope.</param>
public sealed record TenantContext(Tenant Tenant, TenantMembership Membership, Guid? ActiveCompanyId, BranchScope Branches);
