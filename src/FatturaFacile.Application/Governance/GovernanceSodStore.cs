// <copyright file="GovernanceSodStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The records segregation of duties reads and writes.</summary>
/// <param name="Rules">The rules of a named company.</param>
/// <param name="Exceptions">The exceptions of a named company.</param>
/// <param name="ViolationReader">The violations of a named company.</param>
/// <param name="Violations">The violations.</param>
/// <param name="Modules">The module access rules.</param>
public sealed record GovernanceSodStore(
    ICrossTenantReader<GovSodRule> Rules,
    ICrossTenantReader<GovSodWaiver> Exceptions,
    ICrossTenantReader<GovSodViolation> ViolationReader,
    IRepository<GovSodViolation> Violations,
    IRepository<ModulePermission> Modules);
