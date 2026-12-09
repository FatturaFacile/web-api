// <copyright file="SsoSignInHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SsoSignInHandlerTests
{
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ISsoStateStore> _states = new();
    private readonly Mock<ISecretProtector> _protector = new();
    private readonly Mock<IOidcTokenClient> _tokens = new();
    private readonly Mock<ISsoAccountGateway> _accounts = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<ISsoDomainDirectory> _directory = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly InMemoryRepository<SsoProvider> _providers = new();
    private SsoLoginState? _saved;
    private string? _savedKey;

    public SsoSignInHandlerTests()
    {
        _protector.Setup(p => p.Unprotect(It.IsAny<string>())).Returns((string value) => value.Replace("enc:", string.Empty, StringComparison.Ordinal));
        _states
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<SsoLoginState>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .Callback((string key, SsoLoginState state, TimeSpan _, CancellationToken _) =>
            {
                _savedKey = key;
                _saved = state;
            })
            .Returns(Task.CompletedTask);
        _accounts
            .Setup(a => a.ResolveAsync(It.IsAny<Guid>(), It.IsAny<SsoIdentity>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_userId);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Start_BuildsTheAuthorizationUrl_AndStoresOnlyTheHashOfTheState()
    {
        AddProvider(enabled: true, ready: true);

        var dto = await Start().Handle(new StartSsoLoginCommand(_tenant), CancellationToken.None);

        var query = System.Web.HttpUtility.ParseQueryString(new Uri(dto.AuthorizationUrl).Query);
        Assert.StartsWith("https://idp.test/auth?", dto.AuthorizationUrl, StringComparison.Ordinal);
        Assert.Equal("client", query["client_id"]);
        Assert.Equal("https://app.test/cb", query["redirect_uri"]);
        Assert.Equal(SsoPkce.Challenge(_saved!.CodeVerifier!), query["code_challenge"]);
        Assert.Equal(_saved.Nonce, query["nonce"]);
        Assert.Equal(OpaqueToken.Hash(query["state"]!), _savedKey);
        Assert.Equal(_tenant, _saved.TenantId);
        _tenantProvider.Verify(p => p.SetTenant(_tenant), Times.Once);
    }

    [Fact]
    public async Task Start_AppendsToAnEndpointThatAlreadyHasAQuery()
    {
        AddProvider(enabled: true, ready: true, authorization: "https://idp.test/auth?tenant=1");

        var dto = await Start().Handle(new StartSsoLoginCommand(_tenant), CancellationToken.None);

        Assert.Contains("?tenant=1&response_type=code", dto.AuthorizationUrl, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Start_IsRefusedForADisabledOrIncompleteProvider(bool enabled, bool ready)
    {
        AddProvider(enabled, ready);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Start().Handle(new StartSsoLoginCommand(_tenant), CancellationToken.None));

        Assert.Equal(StartSsoLoginCommandHandler.NotAvailableCode, error.Code);
    }

    [Fact]
    public async Task Complete_ExchangesTheCode_AndResolvesTheAccount()
    {
        AddProvider(enabled: true, ready: true, sync: true, jit: true);
        _states.Setup(s => s.TakeAsync(OpaqueToken.Hash("state-1"), It.IsAny<CancellationToken>())).ReturnsAsync(new SsoLoginState(SsoLoginState.OidcKind, _tenant, "nonce-1", "verifier-1"));
        OidcExchangeRequest? sent = null;
        _tokens
            .Setup(t => t.ExchangeAsync(It.IsAny<OidcExchangeRequest>(), It.IsAny<CancellationToken>()))
            .Callback((OidcExchangeRequest request, CancellationToken _) => sent = request)
            .ReturnsAsync(new SsoIdentity("jane@example.test", "Jane", ["finance"]));

        var result = await Complete().Handle(new CompleteSsoLoginCommand("code-1", "state-1"), CancellationToken.None);

        Assert.Equal(new SsoLoginResult(_userId, _tenant), result);
        Assert.Equal("secret", sent!.ClientSecret);
        Assert.Equal("nonce-1", sent.ExpectedNonce);
        Assert.Equal("verifier-1", sent.CodeVerifier);
        Assert.Equal("groups", sent.RoleClaim);
        _accounts.Verify(a => a.ResolveAsync(_tenant, It.IsAny<SsoIdentity>(), "accountant", true, true, It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SsoLogin && r.AuthMethod == "sso_oidc" && r.SubjectUserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Complete_RefusesUnknownStatesWrongKindsAndUnusableProviders()
    {
        _states.Setup(s => s.TakeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((SsoLoginState?)null);
        var unknown = await Assert.ThrowsAsync<RequestValidationException>(() => Complete().Handle(new CompleteSsoLoginCommand("c", "s"), CancellationToken.None));
        _states.Setup(s => s.TakeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new SsoLoginState(SsoLoginState.SamlKind, _tenant, "n", null));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Complete().Handle(new CompleteSsoLoginCommand("c", "s"), CancellationToken.None));
        _states.Setup(s => s.TakeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new SsoLoginState(SsoLoginState.OidcKind, _tenant, "n", "v"));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Complete().Handle(new CompleteSsoLoginCommand("c", "s"), CancellationToken.None));
        AddProvider(enabled: true, ready: false);

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Complete().Handle(new CompleteSsoLoginCommand("c", "s"), CancellationToken.None));

        Assert.Contains("state", unknown.Errors.Keys);
    }

    [Fact]
    public async Task Processor_RejectsEmailDomainsThatAreNotAllowed()
    {
        var processor = new SsoSignInProcessor(_accounts.Object, _audit.Object);
        var policy = new SsoSignInPolicy(["example.test"], new Dictionary<string, string>(StringComparer.Ordinal), "member", SyncRoleOnLogin: false, JitProvisioning: false);

        var error = await Assert.ThrowsAsync<BadRequestException>(() => processor.CompleteAsync(_tenant, new SsoIdentity("a@other.test", null, []), policy, "sso_oidc", CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => processor.CompleteAsync(_tenant, new SsoIdentity("no-at-sign", null, []), policy, "sso_oidc", CancellationToken.None));
        var accepted = await processor.CompleteAsync(_tenant, new SsoIdentity("a@EXAMPLE.test", null, []), policy, "sso_oidc", CancellationToken.None);

        Assert.Equal("sso_email_domain_not_allowed", error.Code);
        Assert.Equal(_userId, accepted.UserId);
        _accounts.Verify(a => a.ResolveAsync(_tenant, It.IsAny<SsoIdentity>(), "member", false, false, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Discover_NormalizesTheDomain_AndRefusesMalformedOnes()
    {
        var option = new SsoDiscoveryDto(_tenant, "oidc", "Corp");
        _directory.Setup(d => d.FindAsync("example.test", It.IsAny<CancellationToken>())).ReturnsAsync(option);
        var handler = new DiscoverSsoQueryHandler(_directory.Object);

        var byEmail = await handler.Handle(new DiscoverSsoQuery(" Jane@Example.TEST ", null), CancellationToken.None);
        var byDomain = await handler.Handle(new DiscoverSsoQuery(null, "EXAMPLE.test"), CancellationToken.None);
        var unknown = await handler.Handle(new DiscoverSsoQuery(null, "other.test"), CancellationToken.None);
        var bare = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new DiscoverSsoQuery("no-at-sign", null), CancellationToken.None));

        Assert.Equal(option, byEmail);
        Assert.Equal(option, byDomain);
        Assert.Null(unknown);
        Assert.Contains("domain", bare.Errors.Keys);
    }

    [Fact]
    public void Validators_RequireTheirFields()
    {
        var discover = new DiscoverSsoQueryValidator();
        var start = new StartSsoLoginCommandValidator();
        var complete = new CompleteSsoLoginCommandValidator();

        Assert.Equal(["email", "domain"], discover.Validate(new DiscoverSsoQuery(null, null)).Errors.Select(e => e.PropertyName));
        Assert.True(discover.Validate(new DiscoverSsoQuery("a@b.test", null)).IsValid);
        Assert.True(discover.Validate(new DiscoverSsoQuery(null, "b.test")).IsValid);
        Assert.False(discover.Validate(new DiscoverSsoQuery(new string('a', 255), null)).IsValid);
        Assert.Equal(["tenant_id"], start.Validate(new StartSsoLoginCommand(null)).Errors.Select(e => e.PropertyName));
        Assert.True(start.Validate(new StartSsoLoginCommand(_tenant)).IsValid);
        Assert.Equal(["code", "state"], complete.Validate(new CompleteSsoLoginCommand(null, null)).Errors.Select(e => e.PropertyName));
        Assert.False(complete.Validate(new CompleteSsoLoginCommand(new string('c', 2049), new string('s', 257))).IsValid);
        Assert.True(complete.Validate(new CompleteSsoLoginCommand("c", "s")).IsValid);
    }

    private StartSsoLoginCommandHandler Start() => new(_providers, _tenantProvider.Object, _states.Object);

    private CompleteSsoLoginCommandHandler Complete() =>
        new(_providers, _tenantProvider.Object, _states.Object, _protector.Object, _tokens.Object, new SsoSignInProcessor(_accounts.Object, _audit.Object), _unitOfWork.Object);

    private void AddProvider(bool enabled, bool ready, string authorization = "https://idp.test/auth", bool sync = false, bool jit = false)
    {
        var provider = new SsoProvider("Corp", "https://idp.test", "https://app.test/cb", "client");
        provider.AssignTenant(_tenant);
        provider.SetEndpoints(authorization, "https://idp.test/token", "https://idp.test/keys", null, null);
        if (ready)
        {
            provider.SetClientSecret("enc:secret");
        }

        provider.Configure(ready ? ["example.test"] : [], "groups", /*lang=json,strict*/ """{"finance":"accountant"}""", "member", sync, jit, enabled);
        _providers.Items.Add(provider);
    }
}
