// <copyright file="SamlProviderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class SamlProviderTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_TrimsAndRejectsBlankArguments()
    {
        var provider = new SamlProvider(" Azure ", " entity ", " https://idp.test/sso ");

        Assert.Equal("Azure", provider.Name);
        Assert.Equal("entity", provider.IdpEntityId);
        Assert.Equal("https://idp.test/sso", provider.IdpSsoUrl);
        Assert.False(provider.Enabled);
        _ = Assert.Throws<ArgumentException>(() => new SamlProvider(string.Empty, "e", "u"));
        _ = Assert.Throws<ArgumentException>(() => new SamlProvider("n", string.Empty, "u"));
        _ = Assert.Throws<ArgumentException>(() => new SamlProvider("n", "e", string.Empty));
    }

    [Fact]
    public void Connect_StoresDistinctCertificatesAndOptionalUrls()
    {
        var provider = new SamlProvider("n", "e", "u");

        provider.Connect(" N2 ", " E2 ", " U2 ", " slo ", " meta ", [" cert ", "cert", " ", "cert2"]);

        Assert.Equal("N2", provider.Name);
        Assert.Equal("E2", provider.IdpEntityId);
        Assert.Equal("U2", provider.IdpSsoUrl);
        Assert.Equal("slo", provider.IdpSloUrl);
        Assert.Equal("meta", provider.IdpMetadataUrl);
        Assert.Equal(["cert", "cert2"], provider.IdpCertificates);

        provider.Connect("N", "E", "U", " ", null, []);
        Assert.Null(provider.IdpSloUrl);
        Assert.Null(provider.IdpMetadataUrl);
        Assert.Empty(provider.IdpCertificates);
    }

    [Fact]
    public void Connect_RejectsInvalidArguments()
    {
        var provider = new SamlProvider("n", "e", "u");

        _ = Assert.Throws<ArgumentException>(() => provider.Connect(string.Empty, "e", "u", null, null, []));
        _ = Assert.Throws<ArgumentException>(() => provider.Connect("n", string.Empty, "u", null, null, []));
        _ = Assert.Throws<ArgumentException>(() => provider.Connect("n", "e", string.Empty, null, null, []));
        _ = Assert.Throws<ArgumentNullException>(() => provider.Connect("n", "e", "u", null, null, null!));
    }

    [Fact]
    public void MappingRolesKeysAndAllowListAreStored()
    {
        var provider = new SamlProvider("n", "e", "u");
        var tenant = Guid.NewGuid();

        provider.AssignTenant(tenant);
        provider.MapAttributes(" mail ", " name ", " role ");
        provider.HandleRoles(" {} ", " member ", syncRoleOnLogin: true, jitProvisioning: true);
        provider.Allow(["A.test", "a.test", " "], enabled: true);
        provider.SetServiceProviderKey(" key ", " cert ");
        provider.MarkMetadataRefreshed(Now);

        Assert.Equal(tenant, provider.TenantId);
        Assert.Equal("mail", provider.EmailAttribute);
        Assert.Equal("name", provider.NameAttribute);
        Assert.Equal("role", provider.RoleAttribute);
        Assert.Equal("{}", provider.RoleMappingJson);
        Assert.Equal("member", provider.DefaultRole);
        Assert.True(provider.SyncRoleOnLogin);
        Assert.True(provider.JitProvisioning);
        Assert.Equal(["a.test"], provider.AllowedEmailDomains);
        Assert.True(provider.Enabled);
        Assert.Equal("key", provider.SpPrivateKeyProtected);
        Assert.Equal("cert", provider.SpCertificate);
        Assert.Equal(Now, provider.MetadataRefreshedAt);

        provider.MapAttributes(null, " ", string.Empty);
        provider.SetServiceProviderKey(null, " ");
        Assert.Null(provider.EmailAttribute);
        Assert.Null(provider.SpCertificate);
        _ = Assert.Throws<ArgumentNullException>(() => provider.Allow(null!, enabled: false));
    }

    [Fact]
    public void Connect_WithItsOwnCertificatesKeepsThem()
    {
        var provider = new SamlProvider("n", "e", "u");
        provider.Connect("n", "e", "u", null, null, ["cert"]);

        provider.Connect("n", "e", "u", null, null, provider.IdpCertificates);

        Assert.Equal(["cert"], provider.IdpCertificates);
    }
}
