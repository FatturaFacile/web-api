// <copyright file="PersonalDataRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The register of the personal data held by this API: the tables of the contacts, their addresses and persons, the records
/// that reference a contact, and the tables that hold no personal data of natural persons. The tables of modules that are not
/// migrated yet (employees, leads, members...) are added when their slices land.
/// </summary>
public static class PersonalDataRegistry
{
    /// <summary>
    /// The key of the contacts table.
    /// </summary>
    public const string Contacts = "contacts";

    /// <summary>
    /// The key of the contact addresses table.
    /// </summary>
    public const string ContactAddresses = "contact_addresses";

    /// <summary>
    /// The key of the contact persons table.
    /// </summary>
    public const string ContactPersons = "contact_persons";

    private const string OperationalNote = "Operational data: erased on request or by retention policy.";

    /// <summary>
    /// Gets the registered tables.
    /// </summary>
    public static IReadOnlyList<PersonalDataEntry> Entries { get; } =
    [
        new(
            Contacts,
            ["Contact"],
            "Customers and suppliers (contacts)",
            "identity",
            ["company_name", "first_name", "last_name", "email", "phone", "pec", "vat_number", "fiscal_code", "uid_number", "iban", "qr_iban"],
            PersonalDataRetention.Erasable,
            "Contact details erased on request; identity kept while accounting records of the contact are within the statutory period (CO art. 958f), to be confirmed.",
            [PrivacySubjectTypes.Contact]),
        new(
            ContactAddresses,
            ["ContactAddress"],
            "Addresses of contacts",
            "contact",
            ["street", "house_number", "postal_code", "city"],
            PersonalDataRetention.Erasable,
            "Erased with the contact unless the contact is on hold for accounting records.",
            [PrivacySubjectTypes.Contact]),
        new(
            ContactPersons,
            ["ContactPerson"],
            "Contact persons of customers",
            "contact",
            ["first_name", "last_name", "email", "phone", "mobile"],
            PersonalDataRetention.Erasable,
            OperationalNote,
            [PrivacySubjectTypes.Contact],
            "updated_at"),
    ];

    /// <summary>
    /// Gets the tables that reference a contact without personal columns of their own.
    /// </summary>
    public static IReadOnlyList<PersonalDataLinkedRecord> LinkedRecords { get; } =
    [
        new("quotes", [PrivacySubjectTypes.Contact], PersonalDataRetention.FiscalRecord, "Commercial record kept with the accounting documents."),
        new("sales_orders", [PrivacySubjectTypes.Contact], PersonalDataRetention.FiscalRecord, "Commercial record kept with the accounting documents."),
        new("delivery_notes", [PrivacySubjectTypes.Contact], PersonalDataRetention.FiscalRecord, "Commercial record kept with the accounting documents."),
        new("invoices", [PrivacySubjectTypes.Contact], PersonalDataRetention.FiscalRecord, "Accounting record: 10 years (Swiss CO art. 958f), to be confirmed."),
        new("sales_returns", [PrivacySubjectTypes.Contact], PersonalDataRetention.FiscalRecord, "Commercial record kept with the accounting documents."),
    ];

    /// <summary>
    /// Gets the tables with personal-looking columns that hold no personal data of natural persons, with the reason.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Exemptions { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["tenants"] = "Data of the company that uses the system (its own tax code, IBAN and addresses), not data of data subjects.",
        ["companies"] = "Legal entities of the corporate group (code, legal name, tax code): companies, not data subjects.",
        ["portal_settings"] = "White-label settings of the company portal (support email of the company), not of data subjects.",
        ["branches"] = "Premises of the company.",
        ["warehouses"] = "Premises of the company.",
    };

    /// <summary>
    /// Finds a registered table.
    /// </summary>
    /// <param name="key">The table name.</param>
    /// <returns>The entry, or <see langword="null"/> when the table is not registered.</returns>
    public static PersonalDataEntry? Find(string key) => Entries.FirstOrDefault(e => string.Equals(e.Table, key, StringComparison.Ordinal));
}
