// <copyright file="EcommercePlumbingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Infrastructure.Ecommerce;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>
/// The parts shared by the drivers: connection failures, JSON reading, replies and the public host check.
/// </summary>
public sealed class EcommercePlumbingTests
{
    [Fact]
    public async Task ConnectionFailures_AreReportedAsUnreachableShops()
    {
        foreach (var failure in new Exception[] { new TaskCanceledException("timeout"), new InvalidOperationException("bad address"), new HttpRequestException("refused"), new UriFormatException("bad uri") })
        {
            var error = await Assert.ThrowsAsync<EcommerceException>(() => Driver(new ThrowingShopHandler(failure)).PullOrdersAsync(null, default));

            Assert.Equal(EcommerceException.ConnectionFailed, error.Reason);
        }

        _ = await Assert.ThrowsAsync<NotSupportedException>(() => Driver(new ThrowingShopHandler(new NotSupportedException())).PullOrdersAsync(null, default));
    }

    [Fact]
    public async Task ACancelledCall_IsNotReportedAsAShopFailure()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Driver(new ThrowingShopHandler(new TaskCanceledException())).PullOrdersAsync(null, cancelled.Token));
    }

    [Theory]
    [InlineData("5")]
    [InlineData("null")]
    [InlineData("\"text\"")]
    public async Task AnswersThatAreNotDocuments_AreRefused(string body)
    {
        var error = await Assert.ThrowsAsync<EcommerceException>(() => Driver(new StubShopHandler().Reply(HttpStatusCode.OK, body)).PullOrdersAsync(null, default));

        Assert.Equal(EcommerceException.InvalidResponse, error.Reason);
    }

    [Fact]
    public async Task QueryParameters_ExtendAnUrlThatAlreadyHasAQuery()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, "{}");
        var driver = new PrestaShopDriver(new HttpClient(stub), ShopFixtures.Context(EcommerceDrivers.PrestaShop, "https://shop.test/index.php?route="), TimeProvider.System);

        Assert.True(await driver.TestConnectionAsync(default));
        Assert.Equal("?route=/api&output_format=JSON", stub.Calls[0].Uri!.Query);
    }

    [Fact]
    public void Json_ReadsLooselyTypedValues()
    {
        var node = JsonNode.Parse(/*lang=json,strict*/ """{"text":"a","number":12.5,"yes":true,"no":false,"zero":0,"blank":"","list":[1],"object":{}}""");

        Assert.Equal("a", EcommerceJson.Str(EcommerceJson.Get(node, "text")));
        Assert.Equal("12.5", EcommerceJson.Str(EcommerceJson.Get(node, "number")));
        Assert.Equal("7", EcommerceJson.Str(JsonValue.Create(7)));
        Assert.Equal(string.Empty, EcommerceJson.Str(EcommerceJson.Get(node, "object")));
        Assert.Equal(string.Empty, EcommerceJson.Str(null));
        Assert.Null(EcommerceJson.Get(EcommerceJson.Get(node, "list"), "x"));
        Assert.Null(EcommerceJson.Get(null, "x"));
        Assert.Empty(EcommerceJson.Obj(EcommerceJson.Get(node, "list")));
        Assert.Single(EcommerceJson.Items(EcommerceJson.Get(node, "list")));
        Assert.Empty(EcommerceJson.Items(EcommerceJson.Get(node, "object")));
        Assert.Equal("a", EcommerceJson.StrOr(EcommerceJson.Get(node, "text"), "b"));
        Assert.Equal("b", EcommerceJson.StrOr(EcommerceJson.Get(node, "blank"), "b"));
        Assert.Equal(12.5m, EcommerceJson.Dec(EcommerceJson.Get(node, "number")));
        Assert.Equal(0m, EcommerceJson.Dec(EcommerceJson.Get(node, "text")));
        Assert.True(EcommerceJson.Filled(EcommerceJson.Get(node, "yes")));
        Assert.True(EcommerceJson.Filled(EcommerceJson.Get(node, "text")));
        Assert.False(EcommerceJson.Filled(EcommerceJson.Get(node, "no")));
        Assert.False(EcommerceJson.Filled(EcommerceJson.Get(node, "zero")));
        Assert.False(EcommerceJson.Filled(EcommerceJson.Get(node, "blank")));
    }

    [Theory]
    [InlineData(199, false, false)]
    [InlineData(200, true, false)]
    [InlineData(299, true, false)]
    [InlineData(300, false, false)]
    [InlineData(399, false, false)]
    [InlineData(400, false, true)]
    public void Replies_TellSuccessFromError(int status, bool success, bool error)
    {
        var reply = new ShopReply(status, string.Empty, NextLink: null);

        Assert.Equal((success, error), (reply.IsSuccess, reply.IsError));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("127.0.0.1", false)]
    [InlineData("10.1.2.3", false)]
    [InlineData("8.8.8.8", true)]
    [InlineData("localhost", false)]
    [InlineData("shop.invalid", false)]
    public async Task HostCheck_AllowsOnlyPublicAddresses(string host, bool expected)
    {
        var checker = new PublicOutboundHostChecker(Options.Create(new EcommerceOptions()));

        Assert.Equal(expected, await checker.IsPublicHostAsync(host, default));
    }

    [Fact]
    public async Task HostCheck_AllowsPrivateNetworksWhenConfigured()
    {
        var checker = new PublicOutboundHostChecker(Options.Create(new EcommerceOptions { AllowPrivateNetworks = true }));

        Assert.True(await checker.IsPublicHostAsync("127.0.0.1", default));
    }

    private static WooCommerceDriver Driver(HttpMessageHandler handler) =>
        new(new HttpClient(handler), ShopFixtures.Context(EcommerceDrivers.WooCommerce, "https://shop.test"), TimeProvider.System);
}
