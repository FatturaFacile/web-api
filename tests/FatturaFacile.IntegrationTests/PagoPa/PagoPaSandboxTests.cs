// <copyright file="PagoPaSandboxTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the client of the unused HTTP gateway lives as long as the test.

using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Infrastructure.PagoPa;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.PagoPa;

/// <summary>The sandbox simulator and the choice between it and the HTTP gateway.</summary>
public sealed class PagoPaSandboxTests
{
    private static readonly PagoPaGatewayTarget Target = new(Guid.Empty, null, "gpd", "io");

    private readonly SandboxPagoPaGateway _sandbox = new(new Clock());

    [Fact]
    public async Task Sandbox_AcceptsWithIdentifiersDerivedFromTheRequest()
    {
        var connection = await _sandbox.TestConnectionAsync(Target, default);
        var published = await _sandbox.PublishAsync(Target, Request("Debtor"), default);
        var again = await new SandboxPagoPaGateway().PublishAsync(Target, Request("Debtor"), default);
        var message = await _sandbox.NotifyAppIoAsync(Target, Message("RSSMRA"), default);
        var nobody = await _sandbox.NotifyAppIoAsync(Target, Message(string.Empty), default);
        var cancel = await Record.ExceptionAsync(() => _sandbox.CancelAsync(Target, "123", "I", default));

        Assert.True(connection.IsConnected());
        Assert.StartsWith("SBX-", published.ExternalId, StringComparison.Ordinal);
        Assert.Equal(published.ExternalId, again.ExternalId);
        Assert.Equal(Clock.Now.UtcDateTime, published.PublishedAt);
        Assert.StartsWith("SBX-IO-", message.MessageId, StringComparison.Ordinal);
        Assert.Equal(message.MessageId, nobody.MessageId);
        Assert.Null(cancel);
    }

    [Fact]
    public async Task Sandbox_RefusesTheMarkedDebtorAndRecipient()
    {
        var debtor = await Assert.ThrowsAsync<PagoPaGatewayException>(() => _sandbox.PublishAsync(Target, Request("To REJECT please"), default));
        var recipient = await Assert.ThrowsAsync<PagoPaGatewayException>(() => _sandbox.NotifyAppIoAsync(Target, Message("ABCX"), default));

        Assert.Equal((422, "debtor_rejected"), (debtor.GatewayStatus, debtor.GatewayCode));
        Assert.Equal((404, "recipient_not_found"), (recipient.GatewayStatus, recipient.GatewayCode));
    }

    [Theory]
    [InlineData(PagoPaProviders.Http, null)]
    [InlineData(PagoPaProviders.Sandbox, true)]
    public void Resolver_PicksTheGatewayOfTheProvider(string provider, bool? allowSandbox)
    {
        using var client = new HttpClient();
        var options = Options.Create(new PagoPaOptions { AllowSandbox = allowSandbox });
        var http = new HttpPagoPaGateway(client, options);
        var resolver = new PagoPaGatewayResolver(http, _sandbox, options);

        var gateway = resolver.For(provider);

        Assert.Same(string.Equals(provider, PagoPaProviders.Http, StringComparison.Ordinal) ? http : _sandbox, gateway);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    public void Resolver_NeverFallsBackToTheSandbox(bool? allowSandbox)
    {
        using var client = new HttpClient();
        var options = Options.Create(new PagoPaOptions { AllowSandbox = allowSandbox });
        var resolver = new PagoPaGatewayResolver(new HttpPagoPaGateway(client, options), _sandbox, options);

        var refused = Assert.Throws<BusinessRuleViolationException>(() => resolver.For(PagoPaProviders.Sandbox));

        Assert.Equal("pagopa_sandbox_not_allowed", refused.Code);
    }

    private static PagoPaPublishRequest Request(string debtor) =>
        new("IUPD-1", "123", "Creditor", "station", debtor, null, null, new DateOnly(2026, 3, 31), null, []);

    private static PagoPaAppIoMessage Message(string fiscalCode) => new(fiscalCode, "service", "Subject", "Body", "NAV1", 1000, new DateOnly(2026, 3, 31));
}
