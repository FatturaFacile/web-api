// <copyright file="CertifiedMailConnectionException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A connector failure; the message is a connection error key such as "connection_refused".
/// </summary>
public sealed class CertifiedMailConnectionException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="CertifiedMailConnectionException"/> class.</summary>
    public CertifiedMailConnectionException()
        : this("connection_unreachable")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="CertifiedMailConnectionException"/> class.</summary>
    /// <param name="message">The error key.</param>
    public CertifiedMailConnectionException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="CertifiedMailConnectionException"/> class.</summary>
    /// <param name="message">The error key.</param>
    /// <param name="innerException">The cause.</param>
    public CertifiedMailConnectionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
