// <copyright file="AssociationsCatalogSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds certificates and a campaign on top of the association seed.</summary>
public static class AssociationsCatalogSeeder
{
    /// <summary>Seeds the records of a new association.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>The identifiers.</returns>
    public static Task<AssociationsCatalogSeed> SeedCatalogRecordsAsync(this AssociationsFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory);
    }

    private static async Task<AssociationsCatalogSeed> SeedCoreAsync(AssociationsFactory factory)
    {
        var seed = await factory.SeedAssociationAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var files = scope.ServiceProvider.GetRequiredService<IAssociationFileStore>();
        var tenant = seed.World.Tenant;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        T Add<T>(T entity)
            where T : class, FatturaFacile.Domain.Primitives.ITenantEntity
        {
            entity.AssignTenant(tenant);
            _ = db.Add(entity);
            return entity;
        }

        var path = $"tenants/{tenant:N}/associations/certificates/{Guid.NewGuid():N}.pdf";
        await files.SaveAsync(path, "%PDF-1.4 scan"u8.ToArray(), CancellationToken.None);
        var expired = Add(new AssociationMedicalCertificate { MemberId = seed.AdultId, ExpiresOn = today.AddDays(-5), Path = path, OriginalName = "scan.pdf", MimeType = "application/pdf" });
        var expiring = Add(new AssociationMedicalCertificate { MemberId = seed.MinorId, ExpiresOn = today.AddDays(10) });
        var campaign = Add(new AssociationCampaign { Code = "ROOF", Name = "New roof" });
        _ = Add(new AssociationDonation { CampaignId = campaign.Id, Amount = 100m, ReceivedOn = today });
        _ = await db.SaveChangesAsync();
        var contactId = (await db.Set<AssociationMember>().IgnoreQueryFilters().SingleAsync(m => m.Id == seed.AdultId)).ContactId;

        return new AssociationsCatalogSeed(seed, expired.Id, expiring.Id, campaign.Id, contactId);
    }
}
