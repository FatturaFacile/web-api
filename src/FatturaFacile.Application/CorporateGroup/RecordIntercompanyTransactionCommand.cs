// <copyright file="RecordIntercompanyTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CorporateGroup;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Books an operation between two companies of the group on both sides.</summary>
public sealed record RecordIntercompanyTransactionCommand : ICommand<IntercompanyTransactionDetailDto>, ITransactionalRequest
{
    /// <summary>Gets the selling company.</summary>
    public Guid? SellerCompanyId { get; init; }

    /// <summary>Gets the buying company.</summary>
    public Guid? BuyerCompanyId { get; init; }

    /// <summary>Gets the type, "goods" by default.</summary>
    public string? TransactionType { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly? TransactionDate { get; init; }

    /// <summary>Gets the currency, that of the seller by default.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal? NetAmount { get; init; }

    /// <summary>Gets the tax amount.</summary>
    public decimal? TaxAmount { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the reference, the sales invoice number by default.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the lines; one line of the net amount by default.</summary>
    public IReadOnlyList<CorporateIntercompanyDocumentLine>? Lines { get; init; }
}
