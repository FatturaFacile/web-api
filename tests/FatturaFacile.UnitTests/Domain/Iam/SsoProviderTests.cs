// <copyright file="SsoProviderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class SsoProviderTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_TrimsAndAppliesDefaults()
    {
        var provider = new SsoProvider(" Okta ", " https://idp.test ", " https://app.test/cb ", " client ");

        Assert.Equal("Okta", provider.Name);
        Assert.Equal("https://idp.test", provider.Issuer);
        Assert.Equal("https://app.test/cb", provider.RedirectUri);
        Assert.Equal("client", provider.ClientId);
        Assert.Equal("openid email profile", provider.Scopes);
        Assert.Equal("client_secret_post", provider.TokenEndpointAuthMethod);
        Assert.False(provider.Enabled);
    }

    [Fact]
    public void Constructor_RejectsBlankArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new SsoProvider(string.Empty, "i", "r", "c"));
        _ = Assert.Throws<ArgumentException>(() => new SsoProvider("n", string.Empty, "r", "c"));
        _ = Assert.Throws<ArgumentException>(() => new SsoProvider("n", "i", string.Empty, "c"));
        _ = Assert.Throws<ArgumentException>(() => new SsoProvider("n", "i", "r", string.Empty));
    }

    [Fact]
    public void Connect_ReplacesTheConnectionAndFallsBackToDefaults()
    {
        var provider = new SsoProvider("n", "i", "r", "c");

        provider.Connect(" N2 ", " I2 ", " R2 ", " C2 ", " openid ", " private_key_jwt ");
        Assert.Equal("N2", provider.Name);
        Assert.Equal("I2", provider.Issuer);
        Assert.Equal("R2", provider.RedirectUri);
        Assert.Equal("C2", provider.ClientId);
        Assert.Equal("openid", provider.Scopes);
        Assert.Equal("private_key_jwt", provider.TokenEndpointAuthMethod);

        provider.Connect("N3", "I3", "R3", "C3", " ", null);
        Assert.Equal("openid email profile", provider.Scopes);
        Assert.Equal("client_secret_post", provider.TokenEndpointAuthMethod);
    }

    [Fact]
    public void Connect_RejectsBlankArguments()
    {
        var provider = new SsoProvider("n", "i", "r", "c");

        _ = Assert.Throws<ArgumentException>(() => provider.Connect(string.Empty, "i", "r", "c", null, null));
        _ = Assert.Throws<ArgumentException>(() => provider.Connect("n", string.Empty, "r", "c", null, null));
        _ = Assert.Throws<ArgumentException>(() => provider.Connect("n", "i", string.Empty, "c", null, null));
        _ = Assert.Throws<ArgumentException>(() => provider.Connect("n", "i", "r", string.Empty, null, null));
    }

    [Fact]
    public void SecretEndpointsAndConfiguration_AreStored()
    {
        var provider = new SsoProvider("n", "i", "r", "c");
        var tenant = Guid.NewGuid();

        provider.AssignTenant(tenant);
        provider.SetClientSecret("protected");
        provider.SetEndpoints(" a ", " t ", " j ", " e ", " p ");
        provider.MarkDiscovered(Now);
        provider.Configure(["Example.TEST", " ", "example.test", "other.test"], " roles ", " {} ", " member ", syncRoleOnLogin: true, jitProvisioning: true, enabled: true);

        Assert.Equal(tenant, provider.TenantId);
        Assert.Equal("protected", provider.ClientSecretProtected);
        Assert.Equal("a", provider.AuthorizationEndpoint);
        Assert.Equal("t", provider.TokenEndpoint);
        Assert.Equal("j", provider.JwksUri);
        Assert.Equal("e", provider.EndSessionEndpoint);
        Assert.Equal("p", provider.PostLogoutRedirectUri);
        Assert.Equal(Now, provider.DiscoveredAt);
        Assert.Equal(["example.test", "other.test"], provider.AllowedEmailDomains);
        Assert.Equal("roles", provider.RoleClaim);
        Assert.Equal("{}", provider.RoleMappingJson);
        Assert.Equal("member", provider.DefaultRole);
        Assert.True(provider.SyncRoleOnLogin);
        Assert.True(provider.JitProvisioning);
        Assert.True(provider.Enabled);

        provider.SetClientSecret(" ");
        provider.SetEndpoints(null, " ", null, null, null);
        provider.Configure([], null, null, null, syncRoleOnLogin: false, jitProvisioning: false, enabled: false);
        Assert.Null(provider.ClientSecretProtected);
        Assert.Null(provider.AuthorizationEndpoint);
        Assert.Null(provider.RoleClaim);
        Assert.Empty(provider.AllowedEmailDomains);
        _ = Assert.Throws<ArgumentNullException>(() => provider.Configure(null!, null, null, null, syncRoleOnLogin: false, jitProvisioning: false, enabled: false));
    }
}
