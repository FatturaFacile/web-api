// <copyright file="UpstreamFailureException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when an external service the request depends on (for example a central bank feed) fails or answers with
/// something unusable (HTTP 502).
/// </summary>
public sealed class UpstreamFailureException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpstreamFailureException"/> class.
    /// </summary>
    public UpstreamFailureException()
        : this("upstream_failure", "An external service failed.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UpstreamFailureException"/> class with a message.
    /// </summary>
    /// <param name="message">The message.</param>
    public UpstreamFailureException(string message)
        : this("upstream_failure", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UpstreamFailureException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public UpstreamFailureException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UpstreamFailureException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The machine-readable code.</param>
    /// <param name="message">The message.</param>
    /// <param name="parameters">The message parameters.</param>
    public UpstreamFailureException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
