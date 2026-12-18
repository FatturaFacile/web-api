// <copyright file="RealtimeOriginMiddlewareTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Realtime;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RealtimeOriginMiddlewareTests
{
    private static readonly CorsSettings Settings = new() { AllowedOrigins = ["https://app.example.com"] };

    [Theory]
    [InlineData("/api/v1/realtime", true)]
    [InlineData("/api/v1/realtime/negotiate", true)]
    [InlineData("/API/V1/REALTIME", true)]
    [InlineData("/api/v1/realtimex", false)]
    [InlineData("/api/v1/auth/login", false)]
    public void IsHubRequest_MatchesOnlyTheHubRoutes(string path, bool expected) =>
        Assert.Equal(expected, RealtimeOriginMiddleware.IsHubRequest(new PathString(path)));

    [Theory]
    [InlineData(null, true)]
    [InlineData("https://app.example.com", true)]
    [InlineData("https://APP.example.com", true)]
    [InlineData("https://api.example.com", true)]
    [InlineData("https://evil.example.net", false)]
    public void IsAllowed_AcceptsOwnAndConfiguredOriginsOnly(string? origin, bool expected)
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("api.example.com");
        if (origin is not null)
        {
            context.Request.Headers.Origin = origin;
        }

        Assert.Equal(expected, RealtimeOriginMiddleware.IsAllowed(context.Request, Settings));
    }

    [Fact]
    public async Task ForeignOriginOnTheHub_Gets403AndNeverReachesTheHub()
    {
        var reached = false;
        var middleware = new RealtimeOriginMiddleware(
            _ =>
            {
                reached = true;
                return Task.CompletedTask;
            },
            Options.Create(Settings));
        var context = Hub("https://evil.example.net");

        await middleware.InvokeAsync(context);

        Assert.False(reached);
        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
    }

    [Fact]
    public async Task AllowedOriginOrOtherPaths_PassThrough()
    {
        var reached = 0;
        var middleware = new RealtimeOriginMiddleware(
            _ =>
            {
                reached++;
                return Task.CompletedTask;
            },
            Options.Create(Settings));
        var other = new DefaultHttpContext();
        other.Request.Path = "/api/v1/sales";
        other.Request.Headers.Origin = "https://evil.example.net";

        await middleware.InvokeAsync(Hub("https://app.example.com"));
        await middleware.InvokeAsync(other);

        Assert.Equal(2, reached);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(null!));
    }

    private static DefaultHttpContext Hub(string origin)
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("api.example.com");
        context.Request.Path = RealtimeHubSettings.Path;
        context.Request.Headers.Origin = origin;
        return context;
    }
}
