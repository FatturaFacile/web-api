// <copyright file="SaveUs1099RecipientCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Creates a 1099 recipient (Laravel "Us1099Controller@storeRecipient") or updates the supplied fields of one
/// ("updateRecipient"); the contact link is set on creation only.
/// </summary>
/// <param name="Id">The recipient to update, or <see langword="null"/> to create one.</param>
public sealed record SaveUs1099RecipientCommand(Guid? Id = null) : ICommand<Us1099RecipientDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name (required on creation, at most 190 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the business name (at most 190 characters).
    /// </summary>
    public Optional<string?> BusinessName { get; init; }

    /// <summary>
    /// Gets the contact the recipient is linked to (creation only).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the type of the taxpayer identification number; "ein" when it is not sent on creation.
    /// </summary>
    public Optional<string?> TinType { get; init; }

    /// <summary>
    /// Gets the taxpayer identification number (nine digits); <see langword="null"/> forgets it.
    /// </summary>
    public Optional<string?> Tin { get; init; }

    /// <summary>
    /// Gets the address line (at most 190 characters).
    /// </summary>
    public Optional<string?> AddressLine { get; init; }

    /// <summary>
    /// Gets the city (at most 80 characters).
    /// </summary>
    public Optional<string?> City { get; init; }

    /// <summary>
    /// Gets the two letter state code.
    /// </summary>
    public Optional<string?> State { get; init; }

    /// <summary>
    /// Gets the ZIP code (at most 10 characters).
    /// </summary>
    public Optional<string?> Zip { get; init; }

    /// <summary>
    /// Gets the default form; "1099-NEC" when it is not sent on creation.
    /// </summary>
    public Optional<string?> DefaultForm { get; init; }

    /// <summary>
    /// Gets a value indicating whether the recipient is exempt; <see langword="false"/> when it is not sent on creation.
    /// </summary>
    public Optional<bool?> IsExempt { get; init; }

    /// <summary>
    /// Gets the day the W-9 was received.
    /// </summary>
    public Optional<DateOnly?> W9ReceivedOn { get; init; }
}
