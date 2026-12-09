// <copyright file="PaymentRequiredException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when a request needs a budget or a plan the company has used up, such as the monthly AI budget (HTTP 402).
/// </summary>
public sealed class PaymentRequiredException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentRequiredException"/> class.
    /// </summary>
    public PaymentRequiredException()
        : this("payment_required", "Payment is required.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentRequiredException"/> class with a message.
    /// </summary>
    /// <param name="message">The message.</param>
    public PaymentRequiredException(string message)
        : this("payment_required", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentRequiredException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public PaymentRequiredException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentRequiredException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The machine-readable code.</param>
    /// <param name="message">The message.</param>
    /// <param name="parameters">The message parameters.</param>
    public PaymentRequiredException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
