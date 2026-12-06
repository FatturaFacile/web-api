// <copyright file="StoreCpqQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Stores a CPQ quote with its lines ("POST /api/v1/sales-bounded-context/quotes").
/// </summary>
public sealed record StoreCpqQuoteCommand : ICommand<SbcCpqQuoteDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the opportunity identifier.
    /// </summary>
    public Optional<Guid?> OpportunityId { get; init; }

    /// <summary>
    /// Gets the quote number.
    /// </summary>
    public Optional<string?> QuoteNumber { get; init; }

    /// <summary>
    /// Gets the title (required).
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the valid until.
    /// </summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public Optional<string?> PaymentTermsCode { get; init; }

    /// <summary>
    /// Gets the signature standard.
    /// </summary>
    public Optional<string?> SignatureStandard { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public Optional<IReadOnlyList<CpqQuoteLineInput>?> Lines { get; init; }
}
