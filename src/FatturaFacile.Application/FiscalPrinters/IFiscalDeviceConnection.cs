// <copyright file="IFiscalDeviceConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The network connection to a device or to the fiscal cloud.</summary>
public interface IFiscalDeviceConnection
{
    /// <summary>Sends a payload and returns the answer.</summary>
    /// <param name="endpoint">The target.</param>
    /// <param name="operation">"receipt" or "status".</param>
    /// <param name="payload">The payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The raw answer.</returns>
    /// <exception cref="FiscalDeviceUnreachableException">The device did not answer.</exception>
    public Task<string> ExchangeAsync(FiscalDeviceEndpoint endpoint, string operation, string payload, CancellationToken cancellationToken);

    /// <summary>Calls a cloud payment provider over HTTPS; private addresses are refused.</summary>
    /// <param name="request">The call.</param>
    /// <param name="timeoutMs">The time budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer body.</returns>
    /// <exception cref="FiscalDeviceUnreachableException">The provider did not answer successfully.</exception>
    public Task<string> RequestAsync(FiscalCloudRequest request, int timeoutMs, CancellationToken cancellationToken);

    /// <summary>Checks that the device accepts a connection; nothing is printed.</summary>
    /// <param name="endpoint">The target.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FiscalDeviceUnreachableException">The device did not answer.</exception>
    public Task ProbeAsync(FiscalDeviceEndpoint endpoint, CancellationToken cancellationToken);
}
