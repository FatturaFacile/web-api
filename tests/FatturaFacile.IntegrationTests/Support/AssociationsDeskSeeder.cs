// <copyright file="AssociationsDeskSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds a donor, a badge and an application on top of the course seed.</summary>
public static class AssociationsDeskSeeder
{
    /// <summary>Seeds the desk records of a new association.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>The identifiers.</returns>
    public static Task<AssociationsDeskSeed> SeedDeskAsync(this AssociationsFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory);
    }

    private static async Task<AssociationsDeskSeed> SeedCoreAsync(AssociationsFactory factory)
    {
        var seed = await factory.SeedCoursesAsync();
        var tenant = seed.Base.World.Tenant;
        var account = await factory.AddFxAccountAsync(tenant, "3900");
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();

        T Add<T>(T entity)
            where T : class, Domain.Primitives.ITenantEntity
        {
            entity.AssignTenant(tenant);
            _ = db.Add(entity);
            return entity;
        }

        var form = await db.Set<AssociationEnrolmentForm>().IgnoreQueryFilters().SingleAsync(f => f.PublicToken == seed.Base.FormToken);
        var donor = Add(new AssociationDonor { NameProtected = protector.Protect("Maria Rossi") });
        var credential = Add(new AssociationCredential { MemberId = seed.Base.AdultId, Kind = AssociationCredential.BadgeKind, LookupHash = Guid.NewGuid().ToString("N") });
        var application = Add(new AssociationEnrolmentApplication
        {
            FormId = form.Id,
            PayloadProtected = protector.Protect(/*lang=json,strict*/ """{"person":{"first_name":"Anna"}}"""),
            TrackingHash = Guid.NewGuid().ToString("N"),
        });
        _ = await db.SaveChangesAsync();

        return new AssociationsDeskSeed(seed, donor.Id, account, credential.Id, application.Id);
    }
}
