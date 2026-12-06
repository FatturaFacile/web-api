// <copyright file="SaveContactPersonCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Creates a person of a contact ("POST /api/v1/crm/contacts/{id}/persons") or updates the supplied fields of one
/// ("PUT /api/v1/crm/contacts/{id}/persons/{personId}").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="PersonId">The person to update, or <see langword="null"/> to create one.</param>
public sealed record SaveContactPersonCommand(Guid ContactId, Guid? PersonId = null) : ICommand<ContactPersonDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the first name.
    /// </summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>
    /// Gets the last name.
    /// </summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>
    /// Gets the job title.
    /// </summary>
    public Optional<string?> JobTitle { get; init; }

    /// <summary>
    /// Gets the role.
    /// </summary>
    public Optional<string?> Role { get; init; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public Optional<string?> Email { get; init; }

    /// <summary>
    /// Gets the phone number.
    /// </summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>
    /// Gets the mobile number.
    /// </summary>
    public Optional<string?> Mobile { get; init; }

    /// <summary>
    /// Gets the preferred language.
    /// </summary>
    public Optional<string?> Language { get; init; }

    /// <summary>
    /// Gets the primary flag.
    /// </summary>
    public Optional<bool?> IsPrimary { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
