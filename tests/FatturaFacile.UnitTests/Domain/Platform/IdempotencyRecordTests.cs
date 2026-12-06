// <copyright file="IdempotencyRecordTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class IdempotencyRecordTests
{
    private static readonly DateTime Expiry = new(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_SetsValuesAndUpperCasesMethod()
    {
        var user = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        var record = new IdempotencyRecord(user, tenant, "key-1", "post", "/api/x", "hash", Expiry);

        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.Equal(user, record.UserId);
        Assert.Equal(tenant, record.TenantId);
        Assert.Equal("key-1", record.Key);
        Assert.Equal("POST", record.Method);
        Assert.Equal("/api/x", record.Path);
        Assert.Equal("hash", record.RequestHash);
        Assert.Equal(Expiry, record.ExpiresAt);
        Assert.True(record.IsInProgress);
        Assert.Null(record.ResponseStatus);
        Assert.Null(record.ResponseBody);
        Assert.Empty(record.ResponseHeaders);
    }

    [Theory]
    [InlineData(" ", "POST", "/p", "hash")]
    [InlineData("key", "", "/p", "hash")]
    [InlineData("key", "POST", "/p", " ")]
    public void Constructor_BlankArguments_Throw(string key, string method, string path, string hash) =>
        Assert.Throws<ArgumentException>(() => new IdempotencyRecord(Guid.NewGuid(), tenantId: null, key, method, path, hash, Expiry));

    [Fact]
    public void Constructor_NullPath_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", null!, "hash", Expiry));

    [Fact]
    public void Constructor_EmptyPath_IsAllowed() =>
        Assert.Equal(string.Empty, new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", string.Empty, "hash", Expiry).Path);

    [Fact]
    public void MaterializationConstructor_InitializesEmptyValues()
    {
        var record = (IdempotencyRecord)Activator.CreateInstance(typeof(IdempotencyRecord), nonPublic: true)!;

        Assert.Equal(Guid.Empty, record.Id);
        Assert.Equal(string.Empty, record.Key);
        Assert.Equal(string.Empty, record.Method);
        Assert.Equal(string.Empty, record.Path);
        Assert.Equal(string.Empty, record.RequestHash);

        record.EnsureIdentity();

        Assert.NotEqual(Guid.Empty, record.Id);
    }

    [Fact]
    public void EnsureIdentity_ExistingId_IsKept()
    {
        var record = new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", "/p", "hash", Expiry);
        var id = record.Id;

        record.EnsureIdentity();

        Assert.Equal(id, record.Id);
    }

    [Fact]
    public void IsExpired_ComparesWithExpiry()
    {
        var record = new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", "/p", "hash", Expiry);

        Assert.False(record.IsExpired(Expiry.AddTicks(-1)));
        Assert.True(record.IsExpired(Expiry));
        Assert.True(record.IsExpired(Expiry.AddDays(1)));
    }

    [Theory]
    [InlineData("post", "/p", "hash", true)]
    [InlineData("PUT", "/p", "hash", false)]
    [InlineData("POST", "/P", "hash", false)]
    [InlineData("POST", "/p", "HASH", false)]
    public void Matches_ComparesMethodPathAndHash(string method, string path, string hash, bool expected)
    {
        var record = new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", "/p", "hash", Expiry);

        Assert.Equal(expected, record.Matches(method, path, hash));
    }

    [Fact]
    public void Complete_StoresResponseAndReplacesHeaders()
    {
        var record = new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", "/p", "hash", Expiry);
        record.Complete(500, new Dictionary<string, string>(StringComparer.Ordinal) { ["X-Old"] = "1" }, "old");

        record.Complete(201, new Dictionary<string, string>(StringComparer.Ordinal) { ["Location"] = "/x" }, "{}");

        Assert.False(record.IsInProgress);
        Assert.Equal(201, record.ResponseStatus);
        Assert.Equal("{}", record.ResponseBody);
        Assert.Single(record.ResponseHeaders);
        Assert.Equal("/x", record.ResponseHeaders["location"]);
    }

    [Fact]
    public void Complete_NullArguments_Throw()
    {
        var record = new IdempotencyRecord(Guid.NewGuid(), tenantId: null, "key", "POST", "/p", "hash", Expiry);

        Assert.Throws<ArgumentNullException>(() => record.Complete(200, null!, "body"));
        Assert.Throws<ArgumentNullException>(() => record.Complete(200, new Dictionary<string, string>(StringComparer.Ordinal), null!));
    }
}
