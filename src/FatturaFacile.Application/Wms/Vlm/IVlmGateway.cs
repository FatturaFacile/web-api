// <copyright file="IVlmGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The transport to the gateway of a vertical lift module (the Laravel "VlmDriverInterface" with its Modula, Kardex and Haenel
/// drivers). A transport translates the vendor-neutral request of the WMS into the call the gateway of that maker understands and
/// its answers back into WMS statuses. The shipped implementation only logs: the real hardware transport is a known gap.
/// </summary>
public interface IVlmGateway
{
    /// <summary>
    /// Asks the lift to bring the tray of the request to its bay.
    /// </summary>
    /// <param name="call">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer of the gateway.</returns>
    /// <exception cref="VlmGatewayException">The gateway cannot be reached.</exception>
    public Task<VlmDispatchResult> DispatchAsync(VlmGatewayCall call, CancellationToken cancellationToken);

    /// <summary>
    /// Reads the state of a request already sent.
    /// </summary>
    /// <param name="call">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state, worded as a WMS status.</returns>
    /// <exception cref="VlmGatewayException">The gateway cannot be reached.</exception>
    public Task<VlmStatusResult> StatusAsync(VlmGatewayCall call, CancellationToken cancellationToken);

    /// <summary>
    /// Withdraws a request that was not completed yet.
    /// </summary>
    /// <param name="call">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the gateway withdrew the request.</returns>
    /// <exception cref="VlmGatewayException">The gateway cannot be reached.</exception>
    public Task<bool> CancelAsync(VlmGatewayCall call, CancellationToken cancellationToken);

    /// <summary>
    /// Asks whether the gateway answers.
    /// </summary>
    /// <param name="target">The gateway.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the gateway answers.</returns>
    /// <exception cref="VlmGatewayException">The gateway cannot be reached.</exception>
    public Task<bool> PingAsync(VlmGatewayTarget target, CancellationToken cancellationToken);
}
