// <copyright file="SignCpqQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Signs a CPQ quote electronically ("POST /api/v1/sales-bounded-context/quotes/{id}/sign").
/// </summary>
public sealed record SignCpqQuoteCommand : ICommand<SbcCpqQuoteDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the identifier of the record.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the signature standard.
    /// </summary>
    public Optional<string?> SignatureStandard { get; init; }

    /// <summary>
    /// Gets the signer name (required).
    /// </summary>
    public Optional<string?> SignerName { get; init; }

    /// <summary>
    /// Gets the signer email (required).
    /// </summary>
    public Optional<string?> SignerEmail { get; init; }

    /// <summary>
    /// Gets the certificate serial.
    /// </summary>
    public Optional<string?> CertificateSerial { get; init; }
}
