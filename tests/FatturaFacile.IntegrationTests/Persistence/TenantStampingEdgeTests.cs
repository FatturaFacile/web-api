// <copyright file="TenantStampingEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Interceptors;
using FatturaFacile.Infrastructure.Tenancy;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// Which records may be created without a company, or for another company, and by whom.
/// </summary>
public sealed class TenantStampingEdgeTests
{
    [Fact]
    public async Task RecordsWithoutACompany_DependOnTheirKindAndTheUser()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var user = new TestCurrentUser();
        var tenants = new TenantProvider();
        var interceptor = new TenantStampingInterceptor(tenants, new CompanyBranchProvider(), user);
        interceptor.Apply(null);
        UuidV7Interceptor.Apply(null);

        context.Add(new SecurityAuditEntry("login", "ok", DateTime.UnixEpoch));
        interceptor.Apply(context);
        context.ChangeTracker.Clear();

        context.Add(new AcademyLearningTrack("track"));
        var refused = Assert.Throws<ForbiddenAccessException>(() => interceptor.Apply(context));
        Assert.Equal("tenant_context_required", refused.Code);
        user.IsPlatformAdmin = true;
        interceptor.Apply(context);
        context.ChangeTracker.Clear();

        // A platform administrator working for a company may still write for another one.
        var foreign = new CatalogProduct("SKU", "Foreign");
        var owner = Guid.NewGuid();
        foreign.AssignTenant(owner);
        tenants.SetTenant(Guid.NewGuid());
        context.Add(foreign);
        interceptor.Apply(context);
        Assert.Equal(owner, foreign.TenantId);
        user.IsPlatformAdmin = false;
        Assert.Equal("cross_tenant_write", Assert.Throws<ForbiddenAccessException>(() => interceptor.Apply(context)).Code);
    }
}
