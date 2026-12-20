// <copyright file="PagoPaGatewayException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>A failure of the services of the PagoPA intermediary.</summary>
public sealed class PagoPaGatewayException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PagoPaGatewayException"/> class.</summary>
    public PagoPaGatewayException()
        : this("The PagoPA gateway failed.")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PagoPaGatewayException"/> class with a message.</summary>
    /// <param name="message">The message.</param>
    public PagoPaGatewayException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PagoPaGatewayException"/> class with a message and a cause.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public PagoPaGatewayException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PagoPaGatewayException"/> class with what the services answered.</summary>
    /// <param name="message">The message.</param>
    /// <param name="gatewayStatus">The HTTP status of the answer, if any.</param>
    /// <param name="gatewayCode">The error code of the answer, if any.</param>
    /// <param name="networkFailure">Whether the services could not be reached.</param>
    public PagoPaGatewayException(string message, int? gatewayStatus, string? gatewayCode, bool networkFailure = false)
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

    /// <summary>Gets a value indicating whether the services could not be reached.</summary>
    public bool IsNetworkFailure { get; }
}
