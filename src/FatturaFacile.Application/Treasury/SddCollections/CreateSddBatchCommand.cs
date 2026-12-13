// <copyright file="CreateSddBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Prepares a draft collection batch from open receivables.</summary>
public sealed record CreateSddBatchCommand : ICommand<SddCollectionBatchDto>, ITransactionalRequest
{
    /// <summary>Gets the creditor account.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets CORE or B2B.</summary>
    public Optional<string?> Scheme { get; init; }

    /// <summary>Gets the collection date.</summary>
    public Optional<DateOnly?> CollectionDate { get; init; }

    /// <summary>Gets the receivables.</summary>
    public Optional<IReadOnlyList<string>?> ReceivableItemIds { get; init; }

    /// <summary>Gets the creditor identifier (the banking preference by default).</summary>
    public Optional<string?> CreditorIdentifier { get; init; }

    /// <summary>Gets the CBI identifier.</summary>
    public Optional<string?> CbiCuc { get; init; }

    /// <summary>Gets a value indicating whether the advance notices are waived.</summary>
    public Optional<bool?> WaivePrenotification { get; init; }
}
