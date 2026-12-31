// <copyright file="HostComponentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Health;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Localization;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class HostComponentTests
{
    [Theory]
    [InlineData("abc-123_X.y", "abc-123_X.y")]
    [InlineData("bad value!", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void CorrelationId_KeepsSafeValuesOnly(string? candidate, string? expected)
    {
        var normalized = CorrelationIdMiddleware.Normalize(candidate);

        if (expected is null)
        {
            Assert.Equal(32, normalized.Length);
        }
        else
        {
            Assert.Equal(expected, normalized);
        }

        Assert.Equal(32, CorrelationIdMiddleware.Normalize(new string('a', 65)).Length);
    }

    [Theory]
    [InlineData("GET", null, null, false)]
    [InlineData("POST", null, null, false)]
    [InlineData("POST", AuthSettings.SessionCookieName, null, true)]
    [InlineData("POST", AuthSettings.ImpersonationCookieName, null, true)]
    [InlineData("POST", null, "useCookies=true", true)]
    [InlineData("POST", null, "useSessionCookies=true", true)]
    [InlineData("POST", null, "useCookies=nope", false)]
    public void Csrf_ValidatesOnlyUnsafeCookieRequests(string method, string? cookie, string? query, bool expected)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        if (cookie is not null)
        {
            context.Request.Headers.Cookie = cookie + "=value";
        }

        if (query is not null)
        {
            context.Request.QueryString = new QueryString("?" + query);
        }

        Assert.Equal(expected, CsrfProtectionMiddleware.RequiresValidation(context.Request));
        Assert.Throws<ArgumentNullException>(() => CsrfProtectionMiddleware.RequiresValidation(null!));
    }

    [Fact]
    public async Task LocaleProvider_PrefersTheHeaderThenTheUserClaim()
    {
        var provider = new LocaleRequestCultureProvider();
        var header = new DefaultHttpContext();
        header.Request.Headers[LocaleRequestCultureProvider.HeaderName] = "fr";
        var claim = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(FatturaFacileClaimTypes.Locale, "de")], "test")) };

        Assert.Equal("fr-CH", (await provider.DetermineProviderCultureResult(header))!.Cultures[0].Value);
        Assert.Equal("de-CH", (await provider.DetermineProviderCultureResult(claim))!.Cultures[0].Value);
        Assert.Null(await provider.DetermineProviderCultureResult(new DefaultHttpContext()));
        Assert.Throws<ArgumentNullException>(() => LocaleRequestCultureProvider.Resolve(null!));
    }

    [Fact]
    public async Task HealthPayload_ListsTheChecks()
    {
        var report = new HealthReport(
            new Dictionary<string, HealthReportEntry>(StringComparer.Ordinal) { ["db"] = new(HealthStatus.Unhealthy, "down", TimeSpan.FromMilliseconds(5), exception: null, data: null) },
            TimeSpan.FromMilliseconds(5));

        var payload = System.Text.Json.JsonSerializer.Serialize(HealthCheckResponseWriter.BuildPayload(report));

        Assert.Contains("\"status\":\"Unhealthy\"", payload, StringComparison.Ordinal);
        Assert.Contains("\"description\":\"down\"", payload, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => HealthCheckResponseWriter.BuildPayload(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => HealthCheckResponseWriter.WriteAsync(null!, report));
    }

    [Fact]
    public void GridReader_ParsesTheQueryAndWrapsResults()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["per_page"] = "10", ["page"] = "2" });

        var request = GridRequestReader.Read(query);
        var values = GridRequestReader.ToResponse(GridResult.FromValues<int>(new GridValuesResult("code", [], Truncated: false)));

        Assert.Equal(10, request.PerPage);
        Assert.NotNull(values);
        Assert.Throws<ArgumentNullException>(() => GridRequestReader.Read(null!));
        Assert.Throws<ArgumentNullException>(() => GridRequestReader.ToResponse<int>(null!));
    }

    [Fact]
    public void AuthorizationResult_DescribesChallengesAndDenials()
    {
        var handler = Mock.Of<IAuthorizationHandler>();
        var write = new ModuleAccessRequirement("multi_branch", ModuleAccessLevel.Write);
        var read = new ModuleAccessRequirement("multi_branch", ModuleAccessLevel.Read);

        var challenge = ProblemAuthorizationResultHandler.Describe(PolicyAuthorizationResult.Challenge());
        var deniedWrite = ProblemAuthorizationResultHandler.Describe(PolicyAuthorizationResult.Forbid(AuthorizationFailure.Failed([new ModuleAccessFailureReason(handler, write)])));
        var deniedRead = ProblemAuthorizationResultHandler.Describe(PolicyAuthorizationResult.Forbid(AuthorizationFailure.Failed([new ModuleAccessFailureReason(handler, read)])));
        var forbidden = ProblemAuthorizationResultHandler.Describe(PolicyAuthorizationResult.Forbid());

        Assert.Equal(401, challenge.Status);
        Assert.Equal(AccessCodes.ModuleAccessDenied, deniedWrite.Code);
        Assert.Equal("write", deniedWrite.Parameters!["access"]);
        Assert.Equal("read", deniedRead.Parameters!["access"]);
        Assert.Equal("permission_denied", forbidden.Code);
        Assert.Throws<ArgumentNullException>(() => ProblemAuthorizationResultHandler.Describe(null!));
        Assert.Throws<ArgumentNullException>(() => new ModuleAccessFailureReason(handler, null!));
    }

    [Fact]
    public async Task AuthorizationResult_PassesSuccessfulRequestsThrough()
    {
        var called = false;
        var handler = new ProblemAuthorizationResultHandler();
        var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

        await handler.HandleAsync(
            _ =>
            {
                called = true;
                return Task.CompletedTask;
            },
            new DefaultHttpContext(),
            policy,
            PolicyAuthorizationResult.Success());

        Assert.True(called);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.HandleAsync(null!, new DefaultHttpContext(), policy, PolicyAuthorizationResult.Success()));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.HandleAsync(_ => Task.CompletedTask, null!, policy, PolicyAuthorizationResult.Success()));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.HandleAsync(_ => Task.CompletedTask, new DefaultHttpContext(), policy, null!));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ModuleAccessHandler_AsksTheGate(bool allowed)
    {
        var gate = new Mock<IModuleAccessGate>();
        gate.Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), "multi_branch", ModuleAccessLevel.Read, It.IsAny<CancellationToken>())).ReturnsAsync(allowed);
        var attribute = new ModuleAccessAttribute("multi_branch");
        var requirement = Assert.IsType<ModuleAccessRequirement>(Assert.Single(attribute.GetRequirements()));
        var handler = new ModuleAccessHandler(gate.Object, new TestCurrentUser(), Mock.Of<ITenantProvider>());
        var context = new AuthorizationHandlerContext([requirement], new ClaimsPrincipal(), resource: null);

        await handler.HandleAsync(context);

        Assert.Equal(allowed, context.HasSucceeded);
        Assert.Equal("multi_branch", attribute.Module);
        Assert.Equal(ModuleAccessLevel.Read, attribute.Access);
    }

    [Fact]
    public void TenantHeaders_PreferHeadersOverQuery()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[TenantContextHeaders.TenantId] = "from-header";
        context.Request.QueryString = new QueryString("?tenant_id=from-query&user_id=user");

        Assert.Equal("from-header", TenantContextHeaders.Read(context.Request, TenantContextHeaders.TenantId, TenantContextHeaders.TenantIdQuery));
        Assert.Equal("user", TenantContextHeaders.Read(context.Request, TenantContextHeaders.UserId, TenantContextHeaders.UserIdQuery));
        Assert.Null(TenantContextHeaders.Read(context.Request, TenantContextHeaders.BranchId, TenantContextHeaders.BranchIdQuery));
        Assert.Throws<ArgumentNullException>(() => TenantContextHeaders.Read(null!, "a", "b"));
    }

    [Fact]
    public void ReadOnlySafeRoutes_MatchEndpointOrRouteNames()
    {
        var options = new TenancyOptions { ReadOnlySafeRoutes = ["exports.preview", "companies.show"] };
        var named = new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(new EndpointNameMetadata("exports.preview")), "named");
        var routed = new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(new RouteNameMetadata("companies.show")), "routed");
        var anonymous = new Endpoint(_ => Task.CompletedTask, EndpointMetadataCollection.Empty, "anonymous");

        Assert.True(TenantContextMiddleware.IsReadOnlySafeRoute(named, options));
        Assert.True(TenantContextMiddleware.IsReadOnlySafeRoute(routed, options));
        Assert.False(TenantContextMiddleware.IsReadOnlySafeRoute(anonymous, options));
        Assert.Throws<ArgumentNullException>(() => TenantContextMiddleware.IsReadOnlySafeRoute(null!, options));
        Assert.Throws<ArgumentNullException>(() => TenantContextMiddleware.IsReadOnlySafeRoute(anonymous, null!));
    }

    [Fact]
    public void HttpCurrentUser_ReadsTheClaimsOfTheRequest()
    {
        var id = Guid.CreateVersion7();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, "me@test.local"),
                new Claim(FatturaFacileClaimTypes.IsPlatformAdmin, "true"),
                new Claim(FatturaFacileClaimTypes.Locale, "fr"),
                new Claim(FatturaFacileClaimTypes.IsActive, "false"),
            ],
            "test"));
        var signedIn = new HttpCurrentUserService(new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = principal } });
        // HttpContextAccessor keeps the context in a static async local: a second real accessor would see the signed-in one
        var anonymous = new HttpCurrentUserService(Mock.Of<IHttpContextAccessor>());

        Assert.Equal(id, signedIn.UserId);
        Assert.True(signedIn.IsAuthenticated);
        Assert.Equal("me@test.local", signedIn.Email);
        Assert.True(signedIn.IsPlatformAdmin);
        Assert.Equal("fr", signedIn.Locale);
        Assert.False(signedIn.IsActive);
        Assert.Null(anonymous.UserId);
        Assert.False(anonymous.IsAuthenticated);
        Assert.False(anonymous.IsPlatformAdmin);
        Assert.True(anonymous.IsActive);
    }

    [Fact]
    public void Pipeline_RecognizesTheRegistrationEndpoint()
    {
        Assert.True(ApiPipeline.IsRegistration(new PathString("/api/v1/auth/REGISTER")));
        Assert.False(ApiPipeline.IsRegistration(new PathString("/api/v1/auth/login")));
        Assert.False(ApiPipeline.IsRegistration(PathString.Empty));
        Assert.NotEmpty(SecurityHeadersMiddleware.Headers);
        Assert.Throws<ArgumentNullException>(() => XsrfCookieIssuer.Clear(null!));
    }
}
