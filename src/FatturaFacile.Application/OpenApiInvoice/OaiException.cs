// <copyright file="OaiException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A refusal of the OpenAPI.com Invoice integration. The code is stable: the client builds its message key from it.</summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The standard constructors are declared; the last one carries the status and the payload.")]
public sealed class OaiException : DomainException
{
    /// <summary>Initializes a new instance of the <see cref="OaiException"/> class.</summary>
    public OaiException()
        : this(422, "gateway_error", "OpenAPI.com answered with an error.")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OaiException"/> class.</summary>
    /// <param name="message">The message.</param>
    public OaiException(string message)
        : this(422, "gateway_error", message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OaiException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public OaiException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Status = 422;
    }

    /// <summary>Initializes a new instance of the <see cref="OaiException"/> class.</summary>
    /// <param name="status">The HTTP status of the answer.</param>
    /// <param name="code">The code.</param>
    /// <param name="message">The English message.</param>
    /// <param name="extensions">Additional members of the problem details.</param>
    public OaiException(int status, string code, string message, IReadOnlyDictionary<string, object?>? extensions = null)
        : base(code, message, parameters: null)
    {
        Status = status;
        Extensions = extensions;
    }

    /// <summary>Gets the HTTP status of the answer.</summary>
    public int Status { get; }

    /// <summary>Gets the additional members of the problem details.</summary>
    public IReadOnlyDictionary<string, object?>? Extensions { get; }
}
