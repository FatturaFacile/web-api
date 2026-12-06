// <copyright file="SsoSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SsoSupportTests
{
    [Fact]
    public void RoleMapping_RoundTripsAndIgnoresBlankEntries()
    {
        var json = SsoRoleMapping.Serialize(new Dictionary<string, string?> { [" finance "] = " accountant ", ["blank"] = " ", [" "] = "member" });

        var parsed = SsoRoleMapping.Parse(json);

        Assert.Equal("accountant", Assert.Single(parsed).Value);
        Assert.Equal("finance", Assert.Single(parsed).Key);
        Assert.Null(SsoRoleMapping.Serialize(null));
        Assert.Null(SsoRoleMapping.Serialize(new Dictionary<string, string?>()));
        Assert.Null(SsoRoleMapping.Serialize(new Dictionary<string, string?> { ["x"] = null }));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("null")]
    public void RoleMapping_ParsesUnusableJsonAsEmpty(string? json) => Assert.Empty(SsoRoleMapping.Parse(json));

    [Fact]
    public void RoleMapping_ResolvesTheFirstAssignableRole()
    {
        var mapping = new Dictionary<string, string>(StringComparer.Ordinal) { ["boss"] = "owner", ["finance"] = "accountant", ["staff"] = "member" };

        Assert.Equal("accountant", SsoRoleMapping.Resolve(["unknown", "boss", "finance", "staff"], mapping));
        Assert.Null(SsoRoleMapping.Resolve(["boss", "nobody"], mapping));
        Assert.Null(SsoRoleMapping.Resolve([], mapping));
    }

    [Fact]
    public void Roles_ExcludeTheOwner()
    {
        Assert.True(SsoRoles.IsAssignable("admin"));
        Assert.False(SsoRoles.IsAssignable("owner"));
        Assert.False(SsoRoles.IsAssignable(null));
        Assert.False(SsoRoles.IsAssignable("*"));
    }

    [Theory]
    [InlineData("example.com", true)]
    [InlineData("a-b.example.co.uk", true)]
    [InlineData("-example.com", false)]
    [InlineData("example", false)]
    [InlineData("exa mple.com", false)]
    [InlineData(null, false)]
    public void Domains_AreValidated(string? value, bool expected) => Assert.Equal(expected, SsoValidationRules.IsDomain(value));

    [Fact]
    public void Domains_LongerThanTheDnsLimitAreRefused() =>
        Assert.False(SsoValidationRules.IsDomain(string.Join('.', Enumerable.Repeat(new string('a', 60), 5))));

    [Theory]
    [InlineData("https://idp.example.com/path", true)]
    [InlineData("http://localhost:8080/cb", true)]
    [InlineData("http://idp.example.com", false)]
    [InlineData("https://user:pw@idp.example.com", false)]
    [InlineData("ftp://idp.example.com", false)]
    [InlineData("relative/path", false)]
    [InlineData(null, false)]
    public void Urls_MustBeHttpsExceptOnLoopback(string? value, bool expected) => Assert.Equal(expected, SsoValidationRules.IsSecureUrl(value));

    [Theory]
    [InlineData("openid email", true)]
    [InlineData("email profile", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Scopes_MustIncludeOpenId(string? scopes, bool expected) => Assert.Equal(expected, SsoValidationRules.HasOpenIdScope(scopes));

    [Fact]
    public void Pkce_ChallengeFollowsRfc7636()
    {
        var verifier = SsoPkce.CreateVerifier();

        Assert.Equal(43, verifier.Length);
        Assert.Equal("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", SsoPkce.Challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"));
        Assert.NotEqual(verifier, SsoPkce.CreateVerifier());
    }

    [Fact]
    public void Dto_HidesTheSecretAndReportsReadiness()
    {
        var provider = new SsoProvider("Corp", "https://idp.test", "https://app.test/cb", "client");
        provider.SetEndpoints("https://idp.test/a", "https://idp.test/t", "https://idp.test/j", null, null);
        provider.Configure(["example.test"], null, null, null, syncRoleOnLogin: false, jitProvisioning: false, enabled: true);
        var withoutSecret = SsoProviderDto.From(provider);
        provider.SetClientSecret("protected");

        var withSecret = SsoProviderDto.From(provider);

        Assert.False(withoutSecret.HasClientSecret);
        Assert.False(withoutSecret.Ready);
        Assert.True(withSecret.HasClientSecret);
        Assert.True(withSecret.Ready);
        Assert.Empty(withSecret.RoleMapping);
    }
}
