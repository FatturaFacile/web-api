// <copyright file="ScimEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class ScimEntitiesTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ScimToken_IsActiveUntilRevokedOrExpired()
    {
        var open = new ScimToken("hash", "abcd", null);
        var timed = new ScimToken("hash", "abcd", Now.AddDays(1));
        var tenant = Guid.NewGuid();

        open.AssignTenant(tenant);
        open.Touch(Now);

        Assert.True(open.IsActive(Now));
        Assert.True(timed.IsActive(Now));
        Assert.False(timed.IsActive(Now.AddDays(1)));
        Assert.Equal(tenant, open.TenantId);
        Assert.Equal(Now, open.LastUsedAt);
        Assert.Equal("hash", open.TokenHash);
        Assert.Equal("abcd", open.TokenHint);
        Assert.Equal(Now.AddDays(1), timed.ExpiresAt);

        open.Revoke(Now);
        open.Revoke(Now.AddHours(1));
        Assert.False(open.IsActive(Now));
        Assert.Equal(Now, open.RevokedAt);
    }

    [Fact]
    public void ScimToken_RejectsBlankArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new ScimToken(string.Empty, "hint", null));
        _ = Assert.Throws<ArgumentException>(() => new ScimToken("hash", " ", null));
    }

    [Fact]
    public void ScimGroupMapping_TrimsAndRemaps()
    {
        var mapping = new ScimGroupMapping(" Admins ", " admin ");
        var tenant = Guid.NewGuid();

        mapping.AssignTenant(tenant);
        mapping.Remap(" owner ");

        Assert.Equal("Admins", mapping.GroupName);
        Assert.Equal("owner", mapping.Role);
        Assert.Equal(tenant, mapping.TenantId);
        _ = Assert.Throws<ArgumentException>(() => mapping.Remap(" "));
        _ = Assert.Throws<ArgumentException>(() => new ScimGroupMapping(string.Empty, "r"));
        _ = Assert.Throws<ArgumentException>(() => new ScimGroupMapping("g", string.Empty));
    }

    [Fact]
    public void ScimProvisioningLog_DescribesTheOperation()
    {
        var log = new ScimProvisioningLog(" user ", " create ", " success ");
        var token = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        log.AssignTenant(tenant);
        log.Describe(" 42 ", " Jane ", token, " boom ");

        Assert.Equal("user", log.Resource);
        Assert.Equal("create", log.Operation);
        Assert.Equal("success", log.Status);
        Assert.Equal(tenant, log.TenantId);
        Assert.Equal("42", log.ResourceId);
        Assert.Equal("Jane", log.ResourceName);
        Assert.Equal(token, log.ScimTokenId);
        Assert.Equal("boom", log.Error);

        log.Describe(" ", null, null, string.Empty);
        Assert.Null(log.ResourceId);
        Assert.Null(log.ResourceName);
        Assert.Null(log.Error);
        _ = Assert.Throws<ArgumentException>(() => new ScimProvisioningLog(string.Empty, "o", "s"));
        _ = Assert.Throws<ArgumentException>(() => new ScimProvisioningLog("r", string.Empty, "s"));
        _ = Assert.Throws<ArgumentException>(() => new ScimProvisioningLog("r", "o", string.Empty));
    }
}
