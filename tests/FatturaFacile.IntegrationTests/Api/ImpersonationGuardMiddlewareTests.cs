// <copyright file="ImpersonationGuardMiddlewareTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ImpersonationGuardMiddlewareTests
{
    private static readonly Guid ImpersonatedTenant = Guid.NewGuid();

    [Theory]
    [InlineData("POST", "/api/v1/auth/logout", true)]
    [InlineData("GET", "/api/v1/invoices", true)]
    [InlineData("HEAD", "/api/v1/invoices", true)]
    [InlineData("OPTIONS", "/api/v1/invoices", true)]
    [InlineData("GET", "/api/v1/auth/me", true)]
    [InlineData("POST", "/api/v1/invoices", false)]
    [InlineData("GET", "/api/v1/mobile/auth/devices", false)]
    [InlineData("GET", "/api/v1/manage/info", false)]
    [InlineData("POST", "/api/v1/auth/password", false)]
    [InlineData("PUT", "/api/v1/profile/locale", false)]
    [InlineData("POST", "/api/v1/platform/notifications", false)]
    public async Task WithoutACompanyOnlyReadsPass(string method, string path, bool passes) =>
        Assert.Equal(passes, await PassesAsync(method, path, Guid.NewGuid(), tenant: null, companyEndpoint: false));

    [Fact]
    public async Task WithinTheImpersonatedCompanyWritesPass()
    {
        Assert.True(await PassesAsync("POST", "/api/v1/invoices", Guid.NewGuid(), ImpersonatedTenant, companyEndpoint: true));
        Assert.False(await PassesAsync("GET", "/api/v1/invoices", Guid.NewGuid(), Guid.NewGuid(), companyEndpoint: true));
    }

    [Fact]
    public async Task AnOrdinarySessionPasses() =>
        Assert.True(await PassesAsync("POST", "/api/v1/manage/info", actor: null, tenant: null, companyEndpoint: false));

    private static async Task<bool> PassesAsync(string method, string path, Guid? actor, Guid? tenant, bool companyEndpoint)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;
        if (companyEndpoint)
        {
            context.SetEndpoint(new Endpoint(requestDelegate: null, new EndpointMetadataCollection(new RequireTenantContextAttribute()), "company"));
        }

        var impersonation = new Mock<IImpersonationContext>();
        _ = impersonation.SetupGet(i => i.ActorId).Returns(actor);
        _ = impersonation.SetupGet(i => i.ImpersonatedTenantId).Returns(ImpersonatedTenant);
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns(tenant);
        var writer = new ProblemResponseWriter(new Mock<IProblemDetailsService>().Object, new Mock<ITranslator>().Object);
        var passed = false;

        await new ImpersonationGuardMiddleware(_ =>
        {
            passed = true;
            return Task.CompletedTask;
        }).InvokeAsync(context, impersonation.Object, provider.Object, writer);

        Assert.Equal(passed ? StatusCodes.Status200OK : StatusCodes.Status403Forbidden, context.Response.StatusCode);
        return passed;
    }
}
