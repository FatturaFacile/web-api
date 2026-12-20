// <copyright file="DigitalPreservationTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and reads the rows of the digital preservation HTTP tests.</summary>
public static class DigitalPreservationTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/preservation";

    /// <summary>The routes of the batches.</summary>
    public const string Batches = Root + "/batches";

    /// <summary>Gets the first day of a period that holds the documents created today.</summary>
    public static string PeriodFrom => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Gets the last day of a period that holds the documents created today.</summary>
    public static string PeriodTo => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Reads a batch.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The batch.</param>
    /// <returns>The stored batch.</returns>
    public static Task<PreservationBatch> StoredBatchAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<PreservationBatch>().IgnoreQueryFilters().SingleAsync(b => b.Id == id));
    }

    /// <summary>Changes a stored batch.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The batch.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangeBatchAsync(this ApiFactory factory, Guid id, Action<PreservationBatch> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            change(await db.Set<PreservationBatch>().IgnoreQueryFilters().SingleAsync(b => b.Id == id));
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads the periodic checks of a batch.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="batchId">The batch.</param>
    /// <returns>The checks.</returns>
    public static Task<IReadOnlyList<PreservationPeriodicCheck>> StoredChecksAsync(this ApiFactory factory, Guid batchId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationPeriodicCheck>>(async db =>
            await db.Set<PreservationPeriodicCheck>().IgnoreQueryFilters().Where(c => c.BatchId == batchId).OrderBy(c => c.PerformedAt).ToListAsync());
    }

    /// <summary>Seeds a batch of another company, with an empty package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="status">The state of the batch.</param>
    /// <param name="jurisdiction">The regime.</param>
    /// <returns>The batch.</returns>
    public static Task<Guid> SeedBatchAsync(this ApiFactory factory, Guid tenantId, string status = PreservationBatchStatuses.Draft, string jurisdiction = PreservationJurisdictions.Switzerland)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var package = new FatturaFacile.Domain.DocumentTrust.PreservationPackage
            {
                Name = "Seeded " + Guid.NewGuid().ToString("N")[..8],
                DocumentClass = FatturaFacile.Domain.DocumentTrust.PreservationDocumentClasses.Document,
            };
            package.AssignTenant(tenantId);
            _ = db.Set<FatturaFacile.Domain.DocumentTrust.PreservationPackage>().Add(package);
            _ = await db.SaveChangesAsync();
            var batch = new PreservationBatch
            {
                PackageId = package.Id,
                BatchNumber = "SEED-" + Guid.NewGuid().ToString("N")[..8],
                Jurisdiction = jurisdiction,
                DocumentCategory = FatturaFacile.Domain.DocumentTrust.PreservationDocumentClasses.Document,
                PeriodFrom = new DateOnly(2024, 1, 1),
                PeriodTo = new DateOnly(2024, 12, 31),
                Status = status,
            };
            batch.AssignTenant(tenantId);
            _ = db.Set<PreservationBatch>().Add(batch);
            _ = await db.SaveChangesAsync();
            return batch.Id;
        });
    }

    /// <summary>Reads the country of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The country.</returns>
    public static Task<string> TenantCountryAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<Tenant>().IgnoreQueryFilters().Where(t => t.Id == tenantId).Select(t => t.Country).SingleAsync());
    }

    /// <summary>Opens a batch of the documents of the document manager created today, through the API.</summary>
    /// <param name="owner">The client of a user who may write.</param>
    /// <param name="jurisdiction">The regime.</param>
    /// <returns>The batch.</returns>
    public static Task<Guid> OpenBatchAsync(HttpClient owner, string jurisdiction = "ch")
    {
        ArgumentNullException.ThrowIfNull(owner);
        return OpenBatchCoreAsync(owner, jurisdiction);
    }

    /// <summary>Gets the number the n-th batch of the year gets.</summary>
    /// <param name="sequence">The place of the batch.</param>
    /// <returns>The number.</returns>
    public static string BatchNumber(int sequence) => string.Create(CultureInfo.InvariantCulture, $"PB-{DateTime.UtcNow.Year}-{sequence:D5}");

    /// <summary>Uploads some documents of the document manager.</summary>
    /// <param name="owner">The client of a user who may write.</param>
    /// <param name="seed">The text that makes the files unique.</param>
    /// <param name="count">How many documents.</param>
    /// <returns>A task.</returns>
    public static Task UploadDocumentsAsync(HttpClient owner, string seed, int count)
    {
        ArgumentNullException.ThrowIfNull(owner);
        return UploadDocumentsCoreAsync(owner, seed, count);
    }

    private static async Task UploadDocumentsCoreAsync(HttpClient owner, string seed, int count)
    {
        for (var index = 0; index < count; index++)
        {
            _ = await owner.UploadedAsync(string.Create(CultureInfo.InvariantCulture, $"Document {index}"), string.Create(CultureInfo.InvariantCulture, $"{seed}-{index}"));
        }
    }

    private static async Task<Guid> OpenBatchCoreAsync(HttpClient owner, string jurisdiction)
    {
        using var created = await owner.PostAsJsonAsync(Batches, new { document_category = "dms_document", period_from = PeriodFrom, period_to = PeriodTo, jurisdiction });
        Assert.Equal(System.Net.HttpStatusCode.Created, created.StatusCode);
        return (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }
}
