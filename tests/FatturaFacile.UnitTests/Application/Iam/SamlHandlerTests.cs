// <copyright file="SamlHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SamlHandlerTests
{
    private const string Metadata =
        "<md:EntityDescriptor xmlns:md=\"urn:oasis:names:tc:SAML:2.0:metadata\" entityID=\"https://idp.test/e\"><md:IDPSSODescriptor>"
        + "<md:KeyDescriptor use=\"signing\"><ds:KeyInfo xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\"><ds:X509Data><ds:X509Certificate> AB CD </ds:X509Certificate></ds:X509Data></ds:KeyInfo></md:KeyDescriptor>"
        + "<md:KeyDescriptor use=\"encryption\"><ds:KeyInfo xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\"><ds:X509Data><ds:X509Certificate>ZZ</ds:X509Certificate></ds:X509Data></ds:KeyInfo></md:KeyDescriptor>"
        + "<md:SingleSignOnService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST\" Location=\"https://idp.test/post\"/>"
        + "<md:SingleSignOnService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect\" Location=\"https://idp.test/redirect\"/>"
        + "<md:SingleLogoutService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST\" Location=\"https://idp.test/slo\"/>"
        + "</md:IDPSSODescriptor></md:EntityDescriptor>";

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ISamlMetadataClient> _metadataClient = new();
    private readonly Mock<ISecretProtector> _protector = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ISsoStateStore> _states = new();
    private readonly Mock<ISamlResponseValidator> _validator = new();
    private readonly Mock<ISsoAccountGateway> _accounts = new();
    private readonly InMemoryRepository<SamlProvider> _providers = new();
    private readonly InMemoryRepository<SsoProvider> _ssoProviders = new();
    private readonly SamlServiceProviderUrls _urls;

    public SamlHandlerTests()
    {
        _urls = new SamlServiceProviderUrls($"https://api.test/{_tenant}/metadata", $"https://api.test/{_tenant}/acs", $"https://api.test/{_tenant}/slo", $"https://api.test/{_tenant}/metadata");
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns(Guid.NewGuid());
        _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _protector.Setup(p => p.Protect(It.IsAny<string>())).Returns((string value) => "enc:" + value);
        _metadataClient.Setup(c => c.FetchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(Metadata);
        _clock.SetupGet(c => c.UtcNow).Returns(IamFixtures.Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _states.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<SsoLoginState>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
    }

    [Fact]
    public void Parser_PrefersTheRedirectBindingAndSkipsEncryptionKeys()
    {
        var parsed = SamlMetadataParser.Parse(Metadata);

        Assert.Equal("https://idp.test/e", parsed!.EntityId);
        Assert.Equal("https://idp.test/redirect", parsed.SsoUrl);
        Assert.Equal("https://idp.test/slo", parsed.SloUrl);
        Assert.Equal(["ABCD"], parsed.Certificates);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("<broken")]
    [InlineData("<root/>")]
    [InlineData("<!DOCTYPE x [<!ENTITY a \"b\">]><x/>")]
    [InlineData("<md:EntityDescriptor xmlns:md=\"urn:oasis:names:tc:SAML:2.0:metadata\" entityID=\"e\"><md:IDPSSODescriptor/></md:EntityDescriptor>")]
    [InlineData("<md:EntityDescriptor xmlns:md=\"urn:oasis:names:tc:SAML:2.0:metadata\"><md:IDPSSODescriptor><md:SingleSignOnService Location=\"https://x.test\"/></md:IDPSSODescriptor></md:EntityDescriptor>")]
    public void Parser_RefusesDocumentsThatAreNotUsableDescriptors(string? xml) => Assert.Null(SamlMetadataParser.Parse(xml));

    [Fact]
    public async Task Upsert_TakesTheMetadataXml_ProtectsThePrivateKeyAndKeepsExplicitOverrides()
    {
        var dto = await Upsert().Handle(
            Command() with
            {
                IdpMetadataXml = Opt.S(Metadata),
                IdpSsoUrl = Opt.S("https://override.test/sso"),
                SpPrivateKey = Opt.S("KEY"),
                SpCertificate = Opt.S("CERT"),
                RoleMapping = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["g"] = "admin" }),
                EmailAttribute = Opt.S("mail"),
                NameAttribute = Opt.S("cn"),
                RoleAttribute = Opt.S("groups"),
                SyncRoleOnLogin = Opt.B(true),
                JitProvisioning = Opt.B(true),
            },
            CancellationToken.None);

        var stored = Assert.Single(_providers.Added);
        Assert.Equal("https://idp.test/e", dto.IdpEntityId);
        Assert.Equal("https://override.test/sso", dto.IdpSsoUrl);
        Assert.Equal("https://idp.test/slo", dto.IdpSloUrl);
        Assert.Equal(1, dto.IdpCertificatesCount);
        Assert.Equal("enc:KEY", stored.SpPrivateKeyProtected);
        Assert.True(dto.HasSpSigningKey);
        Assert.True(dto.Ready);
        Assert.Equal(IamFixtures.Now, dto.MetadataRefreshedAt);
        Assert.Equal("admin", dto.RoleMapping["g"]);
        Assert.Equal(_urls, dto.Sp);
    }

    [Fact]
    public async Task Upsert_FetchesTheMetadataUrl_AndUpdatesAnExistingProviderKeepingTheKey()
    {
        _ = await Upsert().Handle(Command() with { IdpMetadataUrl = Opt.S("https://idp.test/metadata"), SpPrivateKey = Opt.S("KEY") }, CancellationToken.None);

        var updated = await Upsert().Handle(Command() with { Name = Opt.S("Renamed"), IdpSloUrl = Opt.S(null), IdpCertificates = Opt.L("C1", "C2") }, CancellationToken.None);
        var cleared = await Upsert().Handle(Command() with { SpPrivateKey = Opt.S(null) }, CancellationToken.None);

        _metadataClient.Verify(c => c.FetchAsync("https://idp.test/metadata", It.IsAny<CancellationToken>()), Times.Once);
        Assert.Single(_providers.Items);
        Assert.Equal("Renamed", updated.Name);
        Assert.Null(updated.IdpSloUrl);
        Assert.Equal(2, updated.IdpCertificatesCount);
        Assert.True(updated.HasSpSigningKey);
        Assert.False(cleared.HasSpSigningKey);
    }

    [Fact]
    public async Task Upsert_RefusesInvalidMetadataAndMissingIdentityProviderValues()
    {
        var xml = await Assert.ThrowsAsync<RequestValidationException>(() => Upsert().Handle(Command() with { IdpMetadataXml = Opt.S("<x/>") }, CancellationToken.None));
        _metadataClient.Setup(c => c.FetchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync("<x/>");
        var url = await Assert.ThrowsAsync<RequestValidationException>(() => Upsert().Handle(Command() with { IdpMetadataUrl = Opt.S("https://idp.test/m") }, CancellationToken.None));
        var entity = await Assert.ThrowsAsync<RequestValidationException>(() => Upsert().Handle(Command(), CancellationToken.None));
        var sso = await Assert.ThrowsAsync<RequestValidationException>(() => Upsert().Handle(Command() with { IdpEntityId = Opt.S("e") }, CancellationToken.None));

        Assert.Contains("idp_metadata_xml", xml.Errors.Keys);
        Assert.Contains("idp_metadata_url", url.Errors.Keys);
        Assert.Contains("idp_entity_id", entity.Errors.Keys);
        Assert.Contains("idp_sso_url", sso.Errors.Keys);
    }

    [Fact]
    public async Task Upsert_GuardsTheTenantTheUserAndEnforcedSingleSignOn()
    {
        _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SsoOnly = true });
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Upsert().Handle(Command() with { Enabled = Opt.B(false) }, CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Upsert().Handle(Command(), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => Upsert().Handle(Command(), CancellationToken.None));
    }

    [Fact]
    public async Task GetDeleteAndRefresh_WorkOnTheTenantProvider()
    {
        var get = new GetSamlProviderQueryHandler(_providers, _tenantProvider.Object, new FixedUrls(_urls));
        var delete = Delete();
        var refresh = new RefreshSamlMetadataCommandHandler(_providers, _tenantProvider.Object, _metadataClient.Object, new FixedUrls(_urls), _clock.Object, _unitOfWork.Object);
        Assert.Null(await get.Handle(new GetSamlProviderQuery(), CancellationToken.None));
        Assert.False(await delete.Handle(new DeleteSamlProviderCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => refresh.Handle(new RefreshSamlMetadataCommand(), CancellationToken.None));
        _ = await Upsert().Handle(Command() with { IdpMetadataXml = Opt.S(Metadata) }, CancellationToken.None);
        var noUrl = await Assert.ThrowsAsync<RequestValidationException>(() => refresh.Handle(new RefreshSamlMetadataCommand(), CancellationToken.None));
        _ = await Upsert().Handle(Command() with { IdpMetadataUrl = Opt.S("https://idp.test/m") }, CancellationToken.None);

        var refreshed = await refresh.Handle(new RefreshSamlMetadataCommand(), CancellationToken.None);
        var shown = await get.Handle(new GetSamlProviderQuery(), CancellationToken.None);
        var removed = await delete.Handle(new DeleteSamlProviderCommand(), CancellationToken.None);

        Assert.Contains("idp_metadata_url", noUrl.Errors.Keys);
        Assert.Equal("https://idp.test/redirect", refreshed.IdpSsoUrl);
        Assert.NotNull(shown);
        Assert.True(removed);
        Assert.Empty(_providers.Items);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SamlRemoved), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Refresh_RefusesAnUnusableDocument_AndDeleteIsRefusedWhileEnforced()
    {
        _ = await Upsert().Handle(Command() with { IdpMetadataUrl = Opt.S("https://idp.test/m") }, CancellationToken.None);
        _metadataClient.Setup(c => c.FetchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync("<x/>");
        var refresh = new RefreshSamlMetadataCommandHandler(_providers, _tenantProvider.Object, _metadataClient.Object, new FixedUrls(_urls), _clock.Object, _unitOfWork.Object);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => refresh.Handle(new RefreshSamlMetadataCommand(), CancellationToken.None));
        _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SsoOnly = true });
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Delete().Handle(new DeleteSamlProviderCommand(), CancellationToken.None));
        var oidc = new SsoProvider("Corp", "https://idp.test", "https://app.test/cb", "client");
        oidc.AssignTenant(_tenant);
        oidc.Configure(["example.test"], null, null, null, syncRoleOnLogin: false, jitProvisioning: false, enabled: true);
        _ssoProviders.Items.Add(oidc);

        Assert.True(await Delete().Handle(new DeleteSamlProviderCommand(), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => Delete().Handle(new DeleteSamlProviderCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => refresh.Handle(new RefreshSamlMetadataCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => new GetSamlProviderQueryHandler(_providers, _tenantProvider.Object, new FixedUrls(_urls)).Handle(new GetSamlProviderQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task Start_StoresTheRequestIdUnderTheHashedRelayState_AndBuildsTheRedirect()
    {
        _ = await Upsert().Handle(Command() with { IdpMetadataXml = Opt.S(Metadata) }, CancellationToken.None);
        SsoLoginState? saved = null;
        string? key = null;
        _states
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<SsoLoginState>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .Callback((string k, SsoLoginState state, TimeSpan _, CancellationToken _) =>
            {
                key = k;
                saved = state;
            })
            .Returns(Task.CompletedTask);

        var dto = await Start().Handle(new StartSamlLoginCommand(_tenant), CancellationToken.None);

        var query = System.Web.HttpUtility.ParseQueryString(new Uri(dto.RedirectUrl).Query);
        Assert.StartsWith("https://idp.test/redirect?SAMLRequest=", dto.RedirectUrl, StringComparison.Ordinal);
        Assert.Equal(OpaqueToken.Hash(query["RelayState"]!), key);
        Assert.Equal(SsoLoginState.SamlKind, saved!.Kind);
        Assert.StartsWith("_", saved.Nonce, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Start_IsRefusedWithoutAnEnabledProviderWithCertificates()
    {
        var none = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Start().Handle(new StartSamlLoginCommand(_tenant), CancellationToken.None));
        _ = await Upsert().Handle(Command() with { IdpEntityId = Opt.S("e"), IdpSsoUrl = Opt.S("https://idp.test/sso") }, CancellationToken.None);

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Start().Handle(new StartSamlLoginCommand(_tenant), CancellationToken.None));

        Assert.Equal(StartSamlLoginCommandHandler.NotAvailableCode, none.Code);
    }

    [Fact]
    public async Task Complete_ValidatesTheResponse_AndResolvesTheAccount()
    {
        _ = await Upsert().Handle(Command() with { IdpMetadataXml = Opt.S(Metadata), EmailAttribute = Opt.S("mail") }, CancellationToken.None);
        var userId = Guid.NewGuid();
        _accounts.Setup(a => a.ResolveAsync(_tenant, It.IsAny<SsoIdentity>(), "member", false, false, It.IsAny<CancellationToken>())).ReturnsAsync(userId);
        _states.Setup(s => s.TakeAsync(OpaqueToken.Hash("relay"), It.IsAny<CancellationToken>())).ReturnsAsync(new SsoLoginState(SsoLoginState.SamlKind, _tenant, "_req", null));
        SamlResponseContext? context = null;
        _validator
            .Setup(v => v.ValidateAsync(It.IsAny<SamlResponseContext>(), It.IsAny<CancellationToken>()))
            .Callback((SamlResponseContext c, CancellationToken _) => context = c)
            .ReturnsAsync(new SsoIdentity("jane@example.test", "Jane", []));

        var result = await Complete().Handle(new CompleteSamlLoginCommand(_tenant, "response", "relay"), CancellationToken.None);

        Assert.Equal(new SsoLoginResult(userId, _tenant), result);
        Assert.Equal("_req", context!.ExpectedRequestId);
        Assert.Equal("https://idp.test/e", context.IdpEntityId);
        Assert.Equal("mail", context.EmailAttribute);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.AuthMethod == "sso_saml"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Complete_RefusesUnknownProvidersUnknownStatesAndForeignTenants()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Complete().Handle(new CompleteSamlLoginCommand(_tenant, "r", "relay"), CancellationToken.None));
        _ = await Upsert().Handle(Command() with { IdpMetadataXml = Opt.S(Metadata) }, CancellationToken.None);
        _states.Setup(s => s.TakeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((SsoLoginState?)null);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Complete().Handle(new CompleteSamlLoginCommand(_tenant, "r", "relay"), CancellationToken.None));
        _states.Setup(s => s.TakeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new SsoLoginState(SsoLoginState.OidcKind, _tenant, "n", null));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Complete().Handle(new CompleteSamlLoginCommand(_tenant, "r", "relay"), CancellationToken.None));
        _states.Setup(s => s.TakeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new SsoLoginState(SsoLoginState.SamlKind, Guid.NewGuid(), "n", null));

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Complete().Handle(new CompleteSamlLoginCommand(_tenant, "r", "relay"), CancellationToken.None));
    }

    [Fact]
    public async Task MetadataAndLogout_RequireAnEnabledProvider()
    {
        var metadata = new GetSamlServiceProviderMetadataQueryHandler(_providers, _tenantProvider.Object, new FixedUrls(_urls));
        var logout = new HandleSamlLogoutQueryHandler(_providers, _tenantProvider.Object);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => metadata.Handle(new GetSamlServiceProviderMetadataQuery(_tenant), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => logout.Handle(new HandleSamlLogoutQuery(_tenant), CancellationToken.None));
        _ = await Upsert().Handle(Command() with { IdpMetadataXml = Opt.S(Metadata), SpCertificate = Opt.S("-----BEGIN CERTIFICATE-----\nAAAA\nBBBB\n-----END CERTIFICATE-----") }, CancellationToken.None);

        var xml = await metadata.Handle(new GetSamlServiceProviderMetadataQuery(_tenant), CancellationToken.None);

        Assert.Contains("<ds:X509Certificate>AAAABBBB</ds:X509Certificate>", xml, StringComparison.Ordinal);
        Assert.True(await logout.Handle(new HandleSamlLogoutQuery(_tenant), CancellationToken.None));
    }

    [Fact]
    public void Builders_ProduceEscapedXmlAndRedirectUrls()
    {
        var plain = SamlServiceProviderMetadataBuilder.Build(_urls, certificate: null);
        var xml = SamlAuthnRequestBuilder.BuildXml("_id", IamFixtures.Now, "https://idp.test/sso?a=1&b=2", _urls);
        var url = SamlAuthnRequestBuilder.BuildRedirectUrl("https://idp.test/sso?x=1", xml, "relay state");
        var plainUrl = SamlAuthnRequestBuilder.BuildRedirectUrl("https://idp.test/sso", xml, "r");

        Assert.DoesNotContain("KeyDescriptor", plain, StringComparison.Ordinal);
        Assert.Contains("entityID=", plain, StringComparison.Ordinal);
        Assert.Contains("Destination=\"https://idp.test/sso?a=1&amp;b=2\"", xml, StringComparison.Ordinal);
        Assert.Contains("IssueInstant=\"2026-05-03T09:00:00Z\"", xml, StringComparison.Ordinal);
        Assert.Contains("&RelayState=relay%20state", url, StringComparison.Ordinal);
        Assert.StartsWith("https://idp.test/sso?x=1&SAMLRequest=", url, StringComparison.Ordinal);
        Assert.StartsWith("https://idp.test/sso?SAMLRequest=", plainUrl, StringComparison.Ordinal);
    }

    [Fact]
    public void Validators_CheckTheSettingsAndTheEndpointsBodies()
    {
        var settings = new UpsertSamlProviderCommandValidator();
        var start = new StartSamlLoginCommandValidator();
        var complete = new CompleteSamlLoginCommandValidator();

        var broken = settings.Validate(new UpsertSamlProviderCommand
        {
            IdpSsoUrl = Opt.S("http://x.test"),
            IdpMetadataUrl = Opt.S("nope"),
            EmailAttribute = Opt.S(new string('x', 256)),
            DefaultRole = Opt.S("owner"),
            AllowedEmailDomains = Opt.L("bad domain"),
            IdpCertificates = Opt.L("1", "2", "3", "4", "5", "6"),
            RoleMapping = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["g"] = "owner" }),
        });
        var tooLong = settings.Validate(Command() with { IdpCertificates = Opt.L(new string('c', 10_001)) });

        Assert.True(settings.Validate(Command()).IsValid);
        var fields = broken.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "name", "idp_sso_url", "idp_metadata_url", "email_attribute", "default_role", "allowed_email_domains", "idp_certificates", "role_mapping" })
        {
            Assert.Contains(field, fields);
        }

        Assert.Contains(tooLong.Errors, e => string.Equals(e.PropertyName, "idp_certificates", StringComparison.Ordinal));
        Assert.Equal(["tenant_id"], start.Validate(new StartSamlLoginCommand(null)).Errors.Select(e => e.PropertyName));
        Assert.True(start.Validate(new StartSamlLoginCommand(_tenant)).IsValid);
        Assert.Equal(["SAMLResponse", "RelayState"], complete.Validate(new CompleteSamlLoginCommand(_tenant, null, null)).Errors.Select(e => e.PropertyName));
        Assert.True(complete.Validate(new CompleteSamlLoginCommand(_tenant, "r", "s")).IsValid);
    }

    private static UpsertSamlProviderCommand Command() => new()
    {
        Name = Opt.S("Corp SAML"),
        AllowedEmailDomains = Opt.L("example.test"),
        DefaultRole = Opt.S("member"),
        Enabled = Opt.B(true),
    };

    private UpsertSamlProviderCommandHandler Upsert() =>
        new(_providers, _tenantProvider.Object, _user.Object, _policies.Object, _metadataClient.Object, _protector.Object, new FixedUrls(_urls), _audit.Object, _clock.Object, _unitOfWork.Object);

    private DeleteSamlProviderCommandHandler Delete() =>
        new(_providers, _ssoProviders, _tenantProvider.Object, _policies.Object, _audit.Object, _unitOfWork.Object);

    private StartSamlLoginCommandHandler Start() =>
        new(_providers, _tenantProvider.Object, _states.Object, new FixedUrls(_urls), _clock.Object);

    private CompleteSamlLoginCommandHandler Complete() =>
        new(_providers, _tenantProvider.Object, _states.Object, new FixedUrls(_urls), _validator.Object, new SsoSignInProcessor(_accounts.Object, _audit.Object), _unitOfWork.Object);

    private sealed class FixedUrls(SamlServiceProviderUrls urls) : ISamlServiceProviderUrls
    {
        public SamlServiceProviderUrls For(Guid tenantId) => urls;
    }
}
