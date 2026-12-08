// <copyright file="EbillPayloadInvalidException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// The invoice, the biller or the recipient lack something the payload needs: a 422 that lists every violation.
/// </summary>
public sealed class EbillPayloadInvalidException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbillPayloadInvalidException"/> class.
    /// </summary>
    public EbillPayloadInvalidException()
        : this("The eBill cannot be built: mandatory data is missing or invalid.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillPayloadInvalidException"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    public EbillPayloadInvalidException(string message)
        : this(message, innerException: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillPayloadInvalidException"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public EbillPayloadInvalidException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Violations = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillPayloadInvalidException"/> class.
    /// </summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The message.</param>
    /// <param name="parameters">The placeholder values.</param>
    public EbillPayloadInvalidException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
        : base(code, message, parameters)
    {
        Violations = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillPayloadInvalidException"/> class.
    /// </summary>
    /// <param name="violations">What is missing.</param>
    public EbillPayloadInvalidException(IReadOnlyList<EbillViolation> violations)
        : base(EbillErrors.PayloadInvalid, "The eBill cannot be built: mandatory data is missing or invalid.", parameters: null)
    {
        Violations = violations;
    }

    /// <summary>Gets what is missing.</summary>
    public IReadOnlyList<EbillViolation> Violations { get; }
}
