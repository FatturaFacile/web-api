// <copyright file="ContactPerson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// A person of a <see cref="Contact"/> company (table "contact_persons"); at most one person per contact is the primary
/// one.
/// </summary>
/// <param name="contactId">The owning contact.</param>
/// <param name="lastName">The last name.</param>
public sealed class ContactPerson(Guid contactId, string lastName) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a name or job title.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The maximum length of a phone number.
    /// </summary>
    public const int PhoneMaxLength = 50;

    /// <summary>
    /// The maximum length of the language code.
    /// </summary>
    public const int LanguageMaxLength = 5;

    /// <summary>
    /// The maximum length of the e-mail address.
    /// </summary>
    public const int EmailMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning contact.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the first name.
    /// </summary>
    public string? FirstName { get; private set; }

    /// <summary>
    /// Gets the last name.
    /// </summary>
    public string LastName { get; private set; } = CatalogText.Required(lastName, NameMaxLength, nameof(lastName));

    /// <summary>
    /// Gets the job title.
    /// </summary>
    public string? JobTitle { get; private set; }

    /// <summary>
    /// Gets the role (see <see cref="ContactPersonRoles"/>).
    /// </summary>
    public string Role { get; private set; } = ContactPersonRoles.Other;

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Gets the phone number.
    /// </summary>
    public string? Phone { get; private set; }

    /// <summary>
    /// Gets the mobile number.
    /// </summary>
    public string? Mobile { get; private set; }

    /// <summary>
    /// Gets the preferred language.
    /// </summary>
    public string? Language { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this is the primary person of the contact.
    /// </summary>
    public bool IsPrimary { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the name and job title.
    /// </summary>
    /// <param name="firstName">The first name, or <see langword="null"/>.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="jobTitle">The job title, or <see langword="null"/>.</param>
    public void SetIdentity(string? firstName, string lastName, string? jobTitle)
    {
        FirstName = CatalogText.Optional(firstName, NameMaxLength, nameof(firstName));
        LastName = CatalogText.Required(lastName, NameMaxLength, nameof(lastName));
        JobTitle = CatalogText.Optional(jobTitle, NameMaxLength, nameof(jobTitle));
    }

    /// <summary>
    /// Sets the role; a missing value restores "other".
    /// </summary>
    /// <param name="role">The role, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The role is not supported.</exception>
    public void SetRole(string? role)
    {
        var value = role ?? ContactPersonRoles.Other;
        Role = ContactPersonRoles.IsValid(value) ? value : throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown contact person role.");
    }

    /// <summary>
    /// Sets the communication channels.
    /// </summary>
    /// <param name="email">The e-mail address, or <see langword="null"/>.</param>
    /// <param name="phone">The phone number, or <see langword="null"/>.</param>
    /// <param name="mobile">The mobile number, or <see langword="null"/>.</param>
    /// <param name="language">The preferred language, or <see langword="null"/>.</param>
    public void SetChannels(string? email, string? phone, string? mobile, string? language)
    {
        Email = CatalogText.Optional(email, EmailMaxLength, nameof(email));
        Phone = CatalogText.Optional(phone, PhoneMaxLength, nameof(phone));
        Mobile = CatalogText.Optional(mobile, PhoneMaxLength, nameof(mobile));
        Language = CatalogText.Optional(language, LanguageMaxLength, nameof(language));
    }

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

    /// <summary>
    /// Marks the person as the primary one of the contact, or not.
    /// </summary>
    /// <param name="isPrimary">The new state.</param>
    public void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;
}
