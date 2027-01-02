// <copyright file="HttpRequestReadersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Claims;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.Security;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class HttpRequestReadersTests
{
    [Fact]
    public void ClientInfo_OutsideARequestKnowsNothing()
    {
        var info = new HttpClientInfo(new HttpContextAccessor());

        Assert.Null(info.IpAddress);
        Assert.Null(info.UserAgent);
        Assert.False(info.UsesCookies);
        Assert.Null(info.CurrentSessionId);
    }

    [Fact]
    public void ClientInfo_ReadsTheAddressTheAgentAndTheSession()
    {
        var session = Guid.NewGuid();
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Loopback;
        context.Request.Headers.UserAgent = new string('a', 600);
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(FatturaFacileClaimTypes.SessionId, session.ToString("D"))]));

        var info = new HttpClientInfo(new HttpContextAccessor { HttpContext = context });

        Assert.Equal("127.0.0.1", info.IpAddress);
        Assert.Equal(500, info.UserAgent!.Length);
        Assert.Equal(session, info.CurrentSessionId);
        Assert.False(info.UsesCookies);
    }

    [Theory]
    [InlineData("?useCookies=true", null, true)]
    [InlineData("?useSessionCookies=True", null, true)]
    [InlineData("?useCookies=false", null, false)]
    [InlineData("?useCookies=x", null, false)]
    [InlineData("", AuthSettings.SessionCookieName, true)]
    public void ClientInfo_UsesCookiesWhenAskedOrAlreadySigned(string query, string? cookie, bool expected)
    {
        var context = new DefaultHttpContext();
        context.Request.QueryString = new QueryString(query);
        if (cookie is not null)
        {
            context.Request.Headers.Cookie = cookie + "=value";
        }

        Assert.Equal(expected, new HttpClientInfo(new HttpContextAccessor { HttpContext = context }).UsesCookies);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("Basic abc", null)]
    [InlineData("bearer  token ", "token")]
    public void Portal_ReadsTheBearerToken(string? header, string? expected)
    {
        var context = new DefaultHttpContext();
        if (header is not null)
        {
            context.Request.Headers.Authorization = header;
        }

        Assert.Equal(expected, PortalHttpRequest.BearerToken(context.Request));
    }

    [Theory]
    [InlineData("?slug=acme", "other", "acme")]
    [InlineData("?slug=", "other", "other")]
    [InlineData("", " ", null)]
    [InlineData("", null, null)]
    public void Portal_ReadsTheSlugOfTheQueryThenOfTheHeader(string query, string? header, string? expected)
    {
        var context = new DefaultHttpContext();
        context.Request.QueryString = new QueryString(query);
        if (header is not null)
        {
            context.Request.Headers["X-Portal-Slug"] = header;
        }

        Assert.Equal(expected, PortalHttpRequest.Slug(context.Request));
    }

    [Fact]
    public async Task Portal_ReadsTheAddressTheAgentAndTheAttachments()
    {
        var context = new DefaultHttpContext();
        var untyped = new FormFile(new MemoryStream([1]), 0, 1, "files", "a.bin") { Headers = new HeaderDictionary() };
        var typed = new FormFile(new MemoryStream([2]), 0, 1, "files", "b.txt") { Headers = new HeaderDictionary(), ContentType = "text/plain" };

        Assert.Equal("127.0.0.1", PortalHttpRequest.IpAddress(context));
        Assert.Null(PortalHttpRequest.UserAgent(context.Request));
        context.Request.Headers.UserAgent = "agent";
        context.Connection.RemoteIpAddress = IPAddress.IPv6Loopback;
        Assert.Equal("agent", PortalHttpRequest.UserAgent(context.Request));
        Assert.Equal("::1", PortalHttpRequest.IpAddress(context));
        Assert.Empty(await PortalHttpRequest.ReadAttachmentsAsync(files: null, CancellationToken.None));
        Assert.Empty(await PortalHttpRequest.ReadAttachmentsAsync([], CancellationToken.None));
        var attachments = await PortalHttpRequest.ReadAttachmentsAsync([untyped, typed], CancellationToken.None);
        Assert.Equal(["application/octet-stream", "text/plain"], attachments.Select(a => a.ContentType));
    }
}
