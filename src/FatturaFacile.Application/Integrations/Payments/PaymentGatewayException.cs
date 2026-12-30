// <copyright file="PaymentGatewayException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>A provider refused a call, or a webhook call is not authentic. The message is safe to show.</summary>
public sealed class PaymentGatewayException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PaymentGatewayException"/> class.</summary>
    public PaymentGatewayException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaymentGatewayException"/> class.</summary>
    /// <param name="message">The message.</param>
    public PaymentGatewayException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaymentGatewayException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public PaymentGatewayException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
