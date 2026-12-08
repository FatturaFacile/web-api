// <copyright file="EbillGatewayException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// The gateway refused a call or could not be reached. HTTP 429, 5xx and network failures are transient.
/// </summary>
public sealed class EbillGatewayException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbillGatewayException"/> class.
    /// </summary>
    public EbillGatewayException()
        : this("The eBill gateway failed.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillGatewayException"/> class with a message.
    /// </summary>
    /// <param name="message">The message.</param>
    public EbillGatewayException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillGatewayException"/> class with a message and a cause.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public EbillGatewayException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillGatewayException"/> class with what the gateway answered.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="gatewayStatus">The HTTP status of the answer, if any.</param>
    /// <param name="gatewayCode">The error code of the answer, if any.</param>
    /// <param name="networkFailure">Whether the gateway could not be reached.</param>
    public EbillGatewayException(string message, int? gatewayStatus, string? gatewayCode, bool networkFailure = false)
        : base(message)
    {
        GatewayStatus = gatewayStatus;
        GatewayCode = gatewayCode;
        IsNetworkFailure = networkFailure;
    }

    /// <summary>Gets the HTTP status of the answer.</summary>
    public int? GatewayStatus { get; }

    /// <summary>Gets the error code of the answer.</summary>
    public string? GatewayCode { get; }

    /// <summary>Gets a value indicating whether the gateway could not be reached.</summary>
    public bool IsNetworkFailure { get; }

    /// <summary>Gets a value indicating whether a later retry may succeed.</summary>
    public bool IsTransient => IsNetworkFailure || GatewayStatus == 429 || GatewayStatus >= 500;
}
