// <copyright file="DigitalPreservationSealingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Sealing and dispatching the digital preservation batches over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DigitalPreservationSealingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Sealing closes the package, hashes the files into a Merkle root and starts the chain.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Seal_ClosesTheBatchAndChainsIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresSeal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await UploadDocumentsAsync(owner, "pres-seal", 3);
        var first = await OpenBatchAsync(owner);
        var next = await OpenBatchAsync(owner);

        using var sealedFirst = await owner.PostAtAsync($"{Batches}/{first}/seal");
        using var sealedNext = await owner.PostAtAsync($"{Batches}/{next}/seal");
        var one = (await sealedFirst.ReadJsonAsync()).GetProperty("data");
        var two = (await sealedNext.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredBatchAsync(first);
        var package = await factory.StoredPackageAsync(stored.PackageId);
        var items = await factory.StoredItemsAsync(stored.PackageId);
        var root = PreservationMerkleTree.Root([.. items.Select(i => i.Sha256)]);

        Assert.Equal(HttpStatusCode.OK, sealedFirst.StatusCode);
        Assert.Equal("sealed", one.GetProperty("status").GetString());
        Assert.Equal(root, one.GetProperty("merkle_root_sha256").GetString());
        Assert.Equal(package.PackageHash, one.GetProperty("pdv_sha256").GetString());
        Assert.Equal(PreservationMerkleTree.ArchiveHash(package.PackageHash!, root, previousBatchSha256: null), one.GetProperty("pda_sha256").GetString());
        Assert.Equal(JsonValueKind.Null, one.GetProperty("previous_batch_sha256").ValueKind);
        Assert.Equal(JsonValueKind.String, one.GetProperty("sealed_at").ValueKind);
        Assert.Equal(JsonValueKind.String, one.GetProperty("retention_until").ValueKind);
        Assert.Equal(3, one.GetProperty("item_count").GetInt32());
        Assert.False(one.GetProperty("has_timestamp").GetBoolean());
        Assert.Equal(PreservationPackageStatuses.Closed, package.Status);
        Assert.Equal(PreservationBatchStatuses.Sealed, stored.Status);
        Assert.NotNull(stored.SealedBy);
        Assert.Equal(one.GetProperty("pda_sha256").GetString(), two.GetProperty("previous_batch_sha256").GetString());
        Assert.NotEqual(one.GetProperty("pda_sha256").GetString(), two.GetProperty("pda_sha256").GetString());
    }

    /// <summary>A batch is sealed once, an empty draft cannot be sealed and only owners and administrators seal.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Seal_RefusesWhatCannotBeSealed()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresSealRefused");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "PresSealRefused"));
        await UploadDocumentsAsync(owner, "pres-seal-refused", 1);
        var batch = await OpenBatchAsync(owner);
        var empty = await factory.SeedBatchAsync(world.Tenant);
        var foreign = await factory.SeedBatchAsync(world.Foreign);

        using var byAccountant = await accountant.PostAtAsync($"{Batches}/{batch}/seal");
        using var readOnly = await reader.PostAtAsync($"{Batches}/{batch}/seal");
        using var denied = await member.PostAtAsync($"{Batches}/{batch}/seal");
        using var noItems = await owner.PostAtAsync($"{Batches}/{empty}/seal");
        using var other = await owner.PostAtAsync($"{Batches}/{foreign}/seal");
        using var unknown = await owner.PostAtAsync($"{Batches}/{Guid.NewGuid()}/seal");
        using var sealedOnce = await owner.PostAtAsync($"{Batches}/{batch}/seal");
        using var again = await owner.PostAtAsync($"{Batches}/{batch}/seal");

        Assert.Equal(HttpStatusCode.Forbidden, byAccountant.StatusCode);
        Assert.Equal("preservation_forbidden", (await byAccountant.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noItems.StatusCode);
        Assert.Equal("preservation_package_empty", (await noItems.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sealedOnce.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("preservation_batch_not_draft", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>When the company has a time stamp authority the sealed batch carries the time stamp.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Seal_TimeStampsTheBatch()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresSealStamp");
        await using var host = factory.WithTimestamper(new StubTimestamper());
        using var owner = await host.CreateClientAsync(world.OwnerEmail);
        await UploadDocumentsAsync(owner, "pres-seal-stamp", 1);
        using var saved = await owner.PutAsJsonAsync(DocumentTrustTestSupport.Root + "/preservation-settings", new
        {
            timestamp = new { tsa_url = DocumentTrustSettingsTestSupport.PublicTsaUrl, tsa_declared_qualified = true },
        });
        var batch = await OpenBatchAsync(owner);

        using var sealedBatch = await owner.PostAtAsync($"{Batches}/{batch}/seal");
        var body = (await sealedBatch.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.True(body.GetProperty("has_timestamp").GetBoolean());
        Assert.Equal(new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc), body.GetProperty("rfc3161_gen_time").GetDateTime().ToUniversalTime());
    }

    /// <summary>Dispatching hands a sealed batch to the conservator once and keeps the receipt.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_HandsTheBatchToTheConservator()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresDispatch");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "PresDispatch"));
        await UploadDocumentsAsync(owner, "pres-dispatch", 1);
        var draft = await OpenBatchAsync(owner);
        var batch = await OpenBatchAsync(owner);
        var foreign = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        using var sealedBatch = await owner.PostAtAsync($"{Batches}/{batch}/seal");

        using var notSealed = await owner.PostAtAsync($"{Batches}/{draft}/dispatch");
        using var byAccountant = await accountant.PostAtAsync($"{Batches}/{batch}/dispatch");
        using var readOnly = await reader.PostAtAsync($"{Batches}/{batch}/dispatch");
        using var denied = await member.PostAtAsync($"{Batches}/{batch}/dispatch");
        using var other = await owner.PostAtAsync($"{Batches}/{foreign}/dispatch");
        using var dispatched = await owner.PostAtAsync($"{Batches}/{batch}/dispatch");
        using var again = await owner.PostAtAsync($"{Batches}/{batch}/dispatch");
        var body = (await dispatched.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredBatchAsync(batch);

        Assert.Equal(HttpStatusCode.OK, sealedBatch.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal("preservation_batch_not_sealed", (await notSealed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byAccountant.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, dispatched.StatusCode);
        Assert.Equal("dispatched", body.GetProperty("status").GetString());
        Assert.StartsWith("LOCAL-", body.GetProperty("external_conservator_id").GetString(), StringComparison.Ordinal);
        Assert.True(body.GetProperty("has_rdv").GetBoolean());
        Assert.Equal(JsonValueKind.String, body.GetProperty("dispatched_at").ValueKind);
        Assert.Equal(PreservationBatchStatuses.Dispatched, stored.Status);
        Assert.Contains(stored.PdaSha256!, stored.RdvReceipt, StringComparison.Ordinal);
        Assert.NotNull(stored.DispatchedBy);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("preservation_batch_already_dispatched", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>A conservator that refuses leaves the batch sealed and answers 409.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_KeepsTheBatchSealedWhenTheConservatorRefuses()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresDispatchFails");
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddScoped<IPreservationConservator>(_ => new RefusingConservator())));
        using var owner = await host.CreateClientAsync(world.OwnerEmail);
        await UploadDocumentsAsync(owner, "pres-dispatch-fails", 1);
        var batch = await OpenBatchAsync(owner);
        using var sealedBatch = await owner.PostAtAsync($"{Batches}/{batch}/seal");

        using var refused = await owner.PostAtAsync($"{Batches}/{batch}/dispatch");
        var stored = await factory.StoredBatchAsync(batch);

        Assert.Equal(HttpStatusCode.OK, sealedBatch.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("preservation_conservator_failed", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(PreservationBatchStatuses.Sealed, stored.Status);
        Assert.Null(stored.ExternalConservatorId);
    }

    private sealed class StubTimestamper : IPreservationTimestamper
    {
        public Task<PreservationTimestampReceipt> StampAsync(string sha256Hex, PreservationTimestampAuthority authority, CancellationToken cancellationToken) =>
            Task.FromResult(new PreservationTimestampReceipt("VE9LRU4=", new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc)));
    }

    private sealed class RefusingConservator : IPreservationConservator
    {
        public Task<ConservatorReceipt> DeliverAsync(ConservatorSubmission submission, CancellationToken cancellationToken) =>
            throw new PreservationConservatorException("The conservator is down.");

        public Task<bool> TestConnectionAsync(string provider, CancellationToken cancellationToken) => Task.FromResult(false);
    }
}
