// <copyright file="GovernanceSodFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Governance;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>Segregation of duties over repository doubles; without rules it allows every assignment.</summary>
public static class GovernanceSodFixtures
{
    /// <summary>Builds the service.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="exceptions">The exceptions.</param>
    /// <param name="violations">The register.</param>
    /// <param name="modules">The module access rules.</param>
    /// <returns>The service.</returns>
    public static GovernanceSod Create(
        InMemoryRepository<GovSodRule>? rules = null,
        InMemoryRepository<GovSodWaiver>? exceptions = null,
        InMemoryRepository<GovSodViolation>? violations = null,
        InMemoryRepository<ModulePermission>? modules = null)
    {
        var register = violations ?? new InMemoryRepository<GovSodViolation>();
        var store = new GovernanceSodStore(
            new InMemoryCrossTenantReader<GovSodRule>(rules ?? new InMemoryRepository<GovSodRule>()),
            new InMemoryCrossTenantReader<GovSodWaiver>(exceptions ?? new InMemoryRepository<GovSodWaiver>()),
            new InMemoryCrossTenantReader<GovSodViolation>(register),
            register,
            modules ?? new InMemoryRepository<ModulePermission>());
        return new GovernanceSod(
            store,
            Mock.Of<ITenantProvider>(),
            Mock.Of<ICurrentUserService>(),
            new GovernanceLedger(Mock.Of<IAuditLedger>()),
            new GovernanceClock(Mock.Of<IDateTimeProvider>(c => c.UtcNow == new DateTime(2027, 1, 10, 0, 0, 0, DateTimeKind.Utc))));
    }
}
