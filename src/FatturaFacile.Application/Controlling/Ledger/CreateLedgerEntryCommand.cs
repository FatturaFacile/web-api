// <copyright file="CreateLedgerEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>Posts a manual analytical adjustment (Laravel "LedgerEntryRequest").</summary>
public sealed record CreateLedgerEntryCommand : ICommand<LedgerEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the posting date.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }

    /// <summary>Gets the account code (up to 40 characters).</summary>
    public Optional<string?> AccountCode { get; init; }

    /// <summary>Gets the nature.</summary>
    public Optional<string?> NatureType { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the job.</summary>
    public Optional<Guid?> JobId { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the product family.</summary>
    public Optional<Guid?> ProductFamilyId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the sales agent.</summary>
    public Optional<Guid?> SalesAgentId { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the description (up to 255 characters).</summary>
    public Optional<string?> Description { get; init; }
}
