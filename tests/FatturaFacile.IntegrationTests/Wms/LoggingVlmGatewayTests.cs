// <copyright file="LoggingVlmGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Infrastructure.Wms;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.IntegrationTests.Wms;

/// <summary>
/// The logging transport shipped for the vertical lifts: it talks to no hardware and accepts a request only when the lift has a
/// gateway endpoint.
/// </summary>
public sealed class LoggingVlmGatewayTests
{
    private readonly LoggingVlmGateway _gateway = new(NullLogger<LoggingVlmGateway>.Instance);

    [Fact]
    public async Task ALiftWithAnEndpoint_AcceptsEveryCallWithoutTouchingHardware()
    {
        var call = CallOf("https://lift.example.test");

        var dispatched = await _gateway.DispatchAsync(call, CancellationToken.None);
        var status = await _gateway.StatusAsync(call with { Status = "in_progress" }, CancellationToken.None);
        var withdrawn = await _gateway.CancelAsync(call, CancellationToken.None);
        var answers = await _gateway.PingAsync(call.Target, CancellationToken.None);

        Assert.Equal((true, "LOG-" + call.CorrelationId, null), (dispatched.Accepted, dispatched.ExternalReference, dispatched.Error));
        Assert.Equal(("in_progress", null), (status.Status, status.Quantity));
        Assert.True(withdrawn);
        Assert.True(answers);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ALiftWithoutAnEndpoint_BehavesLikeAnUnreachableGateway(string? endpoint)
    {
        var call = CallOf(endpoint);

        var dispatch = await Assert.ThrowsAsync<VlmGatewayException>(() => _gateway.DispatchAsync(call, CancellationToken.None));
        _ = await Assert.ThrowsAsync<VlmGatewayException>(() => _gateway.StatusAsync(call, CancellationToken.None));
        _ = await Assert.ThrowsAsync<VlmGatewayException>(() => _gateway.CancelAsync(call, CancellationToken.None));
        _ = await Assert.ThrowsAsync<VlmGatewayException>(() => _gateway.PingAsync(call.Target, CancellationToken.None));

        Assert.Equal(LoggingVlmGateway.NoEndpointText, dispatch.Message);
    }

    [Fact]
    public async Task NullArguments_AreRefused()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.DispatchAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.StatusAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.CancelAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.PingAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void GatewayException_KeepsItsMessageAndCause()
    {
        var cause = new InvalidOperationException("inner");

        Assert.Equal("boom", new VlmGatewayException("boom").Message);
        Assert.Same(cause, new VlmGatewayException("boom", cause).InnerException);
        Assert.NotNull(new VlmGatewayException().Message);
    }

    private static VlmGatewayCall CallOf(string? endpoint) =>
        new(new VlmGatewayTarget(Guid.NewGuid(), "modula", endpoint, AuthToken: "secret-token", SettingsJson: null), Guid.NewGuid().ToString("D"), "pick", "T-1", 1, PositionCode: null, Quantity: 2m, PayloadJson: null, ExternalReference: null, "dispatched", "/callback");
}
