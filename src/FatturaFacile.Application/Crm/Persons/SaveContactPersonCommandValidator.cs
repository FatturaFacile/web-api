// <copyright file="SaveContactPersonCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Validates <see cref="SaveContactPersonCommand"/> with the rules of Laravel "ContactPersonRequest": the last name is
/// required on creation and "sometimes" on update.
/// </summary>
public sealed class SaveContactPersonCommandValidator : OptionalFieldValidator<SaveContactPersonCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveContactPersonCommandValidator"/> class.
    /// </summary>
    public SaveContactPersonCommandValidator()
    {
        Text(c => c.FirstName, "first_name", ContactPerson.NameMaxLength);
        RequiredText(c => c.LastName, "last_name", ContactPerson.NameMaxLength, c => c.PersonId is null || c.LastName.HasValue);
        Text(c => c.JobTitle, "job_title", ContactPerson.NameMaxLength);
        Choice(c => c.Role, "role", ContactPersonRoles.All);
        Email(c => c.Email, "email", ContactPerson.EmailMaxLength);
        Text(c => c.Phone, "phone", ContactPerson.PhoneMaxLength);
        Text(c => c.Mobile, "mobile", ContactPerson.PhoneMaxLength);
        Text(c => c.Language, "language", ContactPerson.LanguageMaxLength);
    }
}
