// <copyright file="DocumentSigningException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The certificate or the private key of the company cannot sign.</summary>
public sealed class DocumentSigningException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="DocumentSigningException"/> class.</summary>
    public DocumentSigningException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DocumentSigningException"/> class.</summary>
    /// <param name="message">The message.</param>
    public DocumentSigningException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DocumentSigningException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public DocumentSigningException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
