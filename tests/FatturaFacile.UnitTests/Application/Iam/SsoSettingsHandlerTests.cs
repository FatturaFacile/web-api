// <copyright file="SsoSettingsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SsoSettingsHandlerTests
{
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ISecretProtector> _protector = new();
    private readonly Mock<IOidcDiscoveryClient> _discovery = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly InMemoryRepository<SsoProvider> _providers = new();
    private readonly InMemoryRepository<SamlProvider> _samlProviders = new();

    public SsoSettingsHandlerTests()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns(Guid.NewGuid());
        _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _protector.Setup(p => p.Protect(It.IsAny<string>())).Returns((string value) => "enc:" + value);
        _discovery
            .Setup(d => d.DiscoverAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OidcDiscoveryDocument("https://idp.test", "https://idp.test/auth", "https://idp.test/token", "https://idp.test/keys", "https://idp.test/logout"));
        _clock.SetupGet(c => c.UtcNow).Returns(IamFixtures.Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Upsert_CreatesTheProvider_ProtectsTheSecretAndReadsTheDiscoveryDocument()
    {
        var dto = await Upsert().Handle(Command() with { UseDiscovery = Opt.B(true), ClientSecret = Opt.S("plain") }, CancellationToken.None);

        var stored = Assert.Single(_providers.Added);
        Assert.Equal(_tenant, stored.TenantId);
        Assert.Equal("enc:plain", stored.ClientSecretProtected);
        Assert.True(dto.HasClientSecret);
        Assert.True(dto.Ready);
        Assert.Equal("https://idp.test/token", dto.TokenEndpoint);
        Assert.Equal(IamFixtures.Now, dto.DiscoveredAt);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SsoConfigured), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Upsert_UpdatesTheProvider_KeepsOrClearsTheSecretAndAppliesExplicitEndpoints()
    {
        _ = await Upsert().Handle(Command() with { ClientSecret = Opt.S("plain") }, CancellationToken.None);

        var kept = await Upsert().Handle(
            Command() with
            {
                Name = Opt.S("Renamed"),
                AuthorizationEndpoint = Opt.S("https://idp.test/a"),
                TokenEndpoint = Opt.S("https://idp.test/t"),
                JwksUri = Opt.S("https://idp.test/j"),
                EndSessionEndpoint = Opt.S("https://idp.test/e"),
                PostLogoutRedirectUri = Opt.S("https://app.test/bye"),
                Scopes = Opt.S("openid groups"),
                TokenEndpointAuthMethod = Opt.S("client_secret_basic"),
                RoleClaim = Opt.S("roles"),
                RoleMapping = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["a"] = "admin" }),
                DefaultRole = Opt.S("member"),
                SyncRoleOnLogin = Opt.B(true),
                JitProvisioning = Opt.B(true),
            },
            CancellationToken.None);
        var cleared = await Upsert().Handle(Command() with { ClientSecret = Opt.S(null) }, CancellationToken.None);

        Assert.Single(_providers.Items);
        Assert.Equal("Renamed", kept.Name);
        Assert.True(kept.HasClientSecret);
        Assert.Equal("https://idp.test/t", kept.TokenEndpoint);
        Assert.Equal("https://idp.test/e", kept.EndSessionEndpoint);
        Assert.Equal("client_secret_basic", kept.TokenEndpointAuthMethod);
        Assert.Equal("admin", kept.RoleMapping["a"]);
        Assert.True(kept.SyncRoleOnLogin);
        Assert.False(cleared.HasClientSecret);
        Assert.False(cleared.Ready);
    }

    [Fact]
    public async Task Upsert_RefusesToDisableTheProviderWhileSingleSignOnIsEnforced()
    {
        _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SsoOnly = true });

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Upsert().Handle(Command() with { Enabled = Opt.B(false) }, CancellationToken.None));

        Assert.Contains("enabled", error.Errors.Keys);
    }

    [Fact]
    public async Task Upsert_RequiresATenantAndAUser()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => Upsert().Handle(Command(), CancellationToken.None));

        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Upsert().Handle(Command(), CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsNullWithoutAProviderAndTheDtoOtherwise()
    {
        var handler = new GetSsoProviderQueryHandler(_providers, _tenantProvider.Object);
        var none = await handler.Handle(new GetSsoProviderQuery(), CancellationToken.None);
        _ = await Upsert().Handle(Command(), CancellationToken.None);

        var some = await handler.Handle(new GetSsoProviderQuery(), CancellationToken.None);

        Assert.Null(none);
        Assert.Equal("Corp", some!.Name);
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new GetSsoProviderQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesTheProvider_AndTreatsNothingToRemoveAsSuccess()
    {
        var handler = Delete();
        var none = await handler.Handle(new DeleteSsoProviderCommand(), CancellationToken.None);
        _ = await Upsert().Handle(Command(), CancellationToken.None);

        var removed = await handler.Handle(new DeleteSsoProviderCommand(), CancellationToken.None);

        Assert.False(none);
        Assert.True(removed);
        Assert.Empty(_providers.Items);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SsoRemoved), It.IsAny<CancellationToken>()), Times.Once);
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new DeleteSsoProviderCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_IsRefusedWhileSingleSignOnIsEnforcedAndNoOtherProviderIsEnabled()
    {
        _ = await Upsert().Handle(Command(), CancellationToken.None);
        _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SsoOnly = true });
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Delete().Handle(new DeleteSsoProviderCommand(), CancellationToken.None));
        var saml = new SamlProvider("SAML", "entity", "https://saml.test/sso");
        saml.AssignTenant(_tenant);
        saml.Allow(["x.test"], enabled: true);
        _samlProviders.Items.Add(saml);

        var removed = await Delete().Handle(new DeleteSsoProviderCommand(), CancellationToken.None);

        Assert.True(removed);
    }

    [Fact]
    public async Task RefreshDiscovery_StoresTheEndpoints_AndReportsAMissingProvider()
    {
        var handler = new RefreshSsoDiscoveryCommandHandler(_providers, _tenantProvider.Object, _discovery.Object, _clock.Object, _unitOfWork.Object);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RefreshSsoDiscoveryCommand(), CancellationToken.None));
        _ = await Upsert().Handle(Command(), CancellationToken.None);

        var dto = await handler.Handle(new RefreshSsoDiscoveryCommand(), CancellationToken.None);

        Assert.Equal("https://idp.test/auth", dto.AuthorizationEndpoint);
        Assert.Equal("https://idp.test/logout", dto.EndSessionEndpoint);
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new RefreshSsoDiscoveryCommand(), CancellationToken.None));
    }

    [Fact]
    public void Validator_AcceptsAValidCommandAndReportsEveryBrokenField()
    {
        var validator = new UpsertSsoProviderCommandValidator();

        var valid = validator.Validate(Command());
        var broken = validator.Validate(new UpsertSsoProviderCommand
        {
            Issuer = Opt.S("ftp://x"),
            RedirectUri = Opt.S("x"),
            AuthorizationEndpoint = Opt.S("nope"),
            ClientSecret = Opt.S(new string('x', 2001)),
            RoleClaim = Opt.S(new string('x', 121)),
            TokenEndpointAuthMethod = Opt.S("bad"),
            Scopes = Opt.S("email"),
            DefaultRole = Opt.S("owner"),
            AllowedEmailDomains = Opt.L("bad domain"),
            RoleMapping = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["g"] = "owner" }),
        });
        var tooMany = validator.Validate(Command() with { AllowedEmailDomains = Opt.L([.. Enumerable.Range(0, 51).Select(i => string.Create(CultureInfo.InvariantCulture, $"d{i}.test"))]) });

        Assert.True(valid.IsValid);
        var fields = broken.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "name", "issuer", "redirect_uri", "client_id", "authorization_endpoint", "client_secret", "role_claim", "token_endpoint_auth_method", "scopes", "default_role", "allowed_email_domains", "role_mapping" })
        {
            Assert.Contains(field, fields);
        }

        Assert.Contains(tooMany.Errors, e => string.Equals(e.PropertyName, "allowed_email_domains", StringComparison.Ordinal));
    }

    private static UpsertSsoProviderCommand Command() => new()
    {
        Name = Opt.S("Corp"),
        Issuer = Opt.S("https://idp.test"),
        RedirectUri = Opt.S("https://app.test/callback"),
        ClientId = Opt.S("client"),
        AllowedEmailDomains = Opt.L("example.test"),
        Enabled = Opt.B(true),
    };

    private UpsertSsoProviderCommandHandler Upsert() =>
        new(_providers, _tenantProvider.Object, _user.Object, _policies.Object, _protector.Object, _discovery.Object, _audit.Object, _clock.Object, _unitOfWork.Object);

    private DeleteSsoProviderCommandHandler Delete() =>
        new(_providers, _samlProviders, _tenantProvider.Object, _policies.Object, _audit.Object, _unitOfWork.Object);
}
