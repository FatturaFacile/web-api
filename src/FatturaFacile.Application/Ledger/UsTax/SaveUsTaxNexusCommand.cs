// <copyright file="SaveUsTaxNexusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Creates a sales tax nexus (Laravel "UsTaxController@storeNexus") or updates the supplied fields of one ("updateNexus"); the
/// state of a nexus never changes.
/// </summary>
/// <param name="Id">The nexus to update, or <see langword="null"/> to create one.</param>
public sealed record SaveUsTaxNexusCommand(Guid? Id = null) : ICommand<UsTaxNexusDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the two letter state code (creation only).
    /// </summary>
    public Optional<string?> State { get; init; }

    /// <summary>
    /// Gets the nexus type (required on creation).
    /// </summary>
    public Optional<string?> NexusType { get; init; }

    /// <summary>
    /// Gets the day the nexus started (required on creation).
    /// </summary>
    public Optional<DateOnly?> EstablishedOn { get; init; }

    /// <summary>
    /// Gets the day the nexus ended; <see langword="null"/> keeps it open.
    /// </summary>
    public Optional<DateOnly?> EndedOn { get; init; }

    /// <summary>
    /// Gets the registration number (at most 60 characters).
    /// </summary>
    public Optional<string?> RegistrationNumber { get; init; }

    /// <summary>
    /// Gets the sales threshold (not negative).
    /// </summary>
    public Optional<decimal?> SalesThreshold { get; init; }

    /// <summary>
    /// Gets the transactions threshold (not negative).
    /// </summary>
    public Optional<int?> TransactionsThreshold { get; init; }
}
