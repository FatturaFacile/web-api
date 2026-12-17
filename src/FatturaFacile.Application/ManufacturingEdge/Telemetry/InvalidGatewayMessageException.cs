// <copyright file="InvalidGatewayMessageException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>A protocol message that cannot be read; the rest of the batch is still processed.</summary>
public sealed class InvalidGatewayMessageException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="InvalidGatewayMessageException"/> class.</summary>
    public InvalidGatewayMessageException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="InvalidGatewayMessageException"/> class.</summary>
    /// <param name="message">The message.</param>
    public InvalidGatewayMessageException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="InvalidGatewayMessageException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public InvalidGatewayMessageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
