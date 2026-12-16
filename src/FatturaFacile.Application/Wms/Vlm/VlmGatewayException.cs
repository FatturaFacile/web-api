// <copyright file="VlmGatewayException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The gateway of a lift could not be reached or answered with a transport error (Laravel "VlmGatewayException").
/// </summary>
public sealed class VlmGatewayException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VlmGatewayException"/> class.
    /// </summary>
    public VlmGatewayException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VlmGatewayException"/> class with a message.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    public VlmGatewayException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VlmGatewayException"/> class with a message and a cause.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The cause.</param>
    public VlmGatewayException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
