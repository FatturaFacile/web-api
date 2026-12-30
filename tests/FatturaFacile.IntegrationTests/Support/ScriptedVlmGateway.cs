// <copyright file="ScriptedVlmGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A lift gateway whose answers the test chooses; it records the calls it receives.
/// </summary>
public sealed class ScriptedVlmGateway : IVlmGateway
{
    private readonly ConcurrentQueue<VlmGatewayCall> _calls = new();

    /// <summary>Gets or sets how a dispatch is answered: "accept", "refuse" or "fail" (the gateway cannot be reached).</summary>
    public string Dispatch { get; set; } = "accept";

    /// <summary>Gets or sets the status the gateway reports when polled.</summary>
    public string Status { get; set; } = WmsVlmRequestStatuses.InProgress;

    /// <summary>Gets or sets the quantity the gateway reports when polled.</summary>
    public decimal? StatusQuantity { get; set; }

    /// <summary>Gets or sets the error the gateway reports when polled.</summary>
    public string? StatusError { get; set; }

    /// <summary>Gets or sets a value indicating whether polling fails as an unreachable gateway.</summary>
    public bool FailStatus { get; set; }

    /// <summary>Gets or sets a value indicating whether the gateway withdraws a request.</summary>
    public bool Withdraws { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether withdrawing fails as an unreachable gateway.</summary>
    public bool FailCancel { get; set; }

    /// <summary>Gets or sets a value indicating whether the gateway answers a ping.</summary>
    public bool Answers { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether pinging fails as an unreachable gateway.</summary>
    public bool FailPing { get; set; }

    /// <summary>Gets the calls received, oldest first.</summary>
    public IReadOnlyList<VlmGatewayCall> Calls => [.. _calls];

    /// <summary>Puts the gateway back to answering everything well.</summary>
    public void Reset()
    {
        Dispatch = "accept";
        Status = WmsVlmRequestStatuses.InProgress;
        StatusQuantity = null;
        StatusError = null;
        FailStatus = false;
        Withdraws = true;
        FailCancel = false;
        Answers = true;
        FailPing = false;
        _calls.Clear();
    }

    /// <inheritdoc/>
    public Task<VlmDispatchResult> DispatchAsync(VlmGatewayCall call, CancellationToken cancellationToken)
    {
        _calls.Enqueue(call);
        return Dispatch switch
        {
            "fail" => throw new VlmGatewayException("Gateway unreachable."),
            "refuse" => Task.FromResult(new VlmDispatchResult(Accepted: false, null, "Tray is locked.", /*lang=json,strict*/ "{\"refused\":true}")),
            _ => Task.FromResult(new VlmDispatchResult(Accepted: true, "EXT-" + call.CorrelationId[..8], Error: null, /*lang=json,strict*/ "{\"queued\":true}")),
        };
    }

    /// <inheritdoc/>
    public Task<VlmStatusResult> StatusAsync(VlmGatewayCall call, CancellationToken cancellationToken) =>
        FailStatus
            ? throw new VlmGatewayException("Status unreachable.")
            : Task.FromResult(new VlmStatusResult(Status, StatusQuantity, StatusError, /*lang=json,strict*/ "{\"polled\":true}"));

    /// <inheritdoc/>
    public Task<bool> CancelAsync(VlmGatewayCall call, CancellationToken cancellationToken) =>
        FailCancel ? throw new VlmGatewayException("Cancel unreachable.") : Task.FromResult(Withdraws);

    /// <inheritdoc/>
    public Task<bool> PingAsync(VlmGatewayTarget target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (string.IsNullOrWhiteSpace(target.EndpointUrl))
        {
            // As the shipped gateway: a lift without endpoint cannot be reached
            throw new VlmGatewayException("The lift has no gateway endpoint.");
        }

        return FailPing ? throw new VlmGatewayException("Ping unreachable.") : Task.FromResult(Answers);
    }
}
