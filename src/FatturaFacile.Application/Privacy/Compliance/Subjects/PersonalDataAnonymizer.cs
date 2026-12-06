// <copyright file="PersonalDataAnonymizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Replaces the personal columns of the registered tables with neutral values (Laravel "PersonalDataAnonymizer"): texts become
/// "REDACTED", e-mail addresses a pseudonym, phone numbers null. The rows are kept, never deleted.
/// </summary>
public static class PersonalDataAnonymizer
{
    /// <summary>
    /// The neutral text.
    /// </summary>
    public const string Redacted = "REDACTED";

    /// <summary>
    /// The neutral company name of a contact.
    /// </summary>
    public const string RedactedContact = "REDACTED CONTACT";

    /// <summary>
    /// Gets the pseudonym e-mail address of a row.
    /// </summary>
    /// <param name="rowId">The identifier of the row.</param>
    /// <returns>The pseudonym address.</returns>
    public static string PseudonymEmail(Guid rowId) => $"anonymized-{rowId}@redacted.invalid";

    /// <summary>
    /// Determines whether a contact person is already anonymised.
    /// </summary>
    /// <param name="person">The person.</param>
    /// <returns><see langword="true"/> when nothing personal is left.</returns>
    public static bool IsAnonymised(ContactPerson person)
    {
        ArgumentNullException.ThrowIfNull(person);
        return NamesAreRedacted(person) && ChannelsAreRedacted(person);
    }

    /// <summary>
    /// Anonymises a contact person.
    /// </summary>
    /// <param name="person">The person.</param>
    public static void Anonymise(ContactPerson person)
    {
        ArgumentNullException.ThrowIfNull(person);
        person.SetIdentity(person.FirstName is null ? null : Redacted, Redacted, person.JobTitle);
        person.SetChannels(person.Email is null ? null : PseudonymEmail(person.Id), phone: null, mobile: null, person.Language);
    }

    /// <summary>
    /// Anonymises a contact address (the country and the type stay).
    /// </summary>
    /// <param name="address">The address.</param>
    public static void Anonymise(ContactAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        address.SetLocation(Redacted, houseNumber: null, Redacted, Redacted, stateCanton: null, address.Country);
    }

    private static bool NamesAreRedacted(ContactPerson person) =>
        string.Equals(person.LastName, Redacted, StringComparison.Ordinal)
        && (person.FirstName is null || string.Equals(person.FirstName, Redacted, StringComparison.Ordinal));

    private static bool ChannelsAreRedacted(ContactPerson person) =>
        (person.Email is null || string.Equals(person.Email, PseudonymEmail(person.Id), StringComparison.Ordinal))
        && person.Phone is null
        && person.Mobile is null;
}
