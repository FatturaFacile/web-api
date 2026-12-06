// <copyright file="PrivacySubjectsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text.Json;
using FatturaFacile.Application.Privacy.Compliance;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

public sealed class PrivacySubjectsTests
{
    [Fact]
    public void Anonymiser_RedactsAPersonAndRecognisesTheResult()
    {
        var person = new ContactPerson(Guid.NewGuid(), "Doe");
        person.SetIdentity("Jane", "Doe", "CEO");
        person.SetChannels("jane@example.test", "123", "456", "it");

        Assert.False(PersonalDataAnonymizer.IsAnonymised(person));

        PersonalDataAnonymizer.Anonymise(person);

        Assert.Equal(PersonalDataAnonymizer.Redacted, person.LastName);
        Assert.Equal(PersonalDataAnonymizer.Redacted, person.FirstName);
        Assert.Equal(PersonalDataAnonymizer.PseudonymEmail(person.Id), person.Email);
        Assert.Null(person.Phone);
        Assert.Null(person.Mobile);
        Assert.True(PersonalDataAnonymizer.IsAnonymised(person));
    }

    [Fact]
    public void Anonymiser_KeepsAbsentFieldsAbsent()
    {
        var person = new ContactPerson(Guid.NewGuid(), "Doe");

        PersonalDataAnonymizer.Anonymise(person);

        Assert.Null(person.FirstName);
        Assert.Null(person.Email);
        Assert.True(PersonalDataAnonymizer.IsAnonymised(person));
        Assert.Throws<ArgumentNullException>(() => PersonalDataAnonymizer.Anonymise((ContactPerson)null!));
        Assert.Throws<ArgumentNullException>(() => PersonalDataAnonymizer.Anonymise((ContactAddress)null!));
        Assert.Throws<ArgumentNullException>(() => PersonalDataAnonymizer.IsAnonymised(null!));
    }

    [Fact]
    public void Anonymiser_RedactsAnAddressAndKeepsTheCountry()
    {
        var address = new ContactAddress(Guid.NewGuid(), "Via Roma", "6900", "Lugano", "CH");
        address.SetLocation("Via Roma", "5", "6900", "Lugano", "TI", "CH");

        PersonalDataAnonymizer.Anonymise(address);

        Assert.Equal(PersonalDataAnonymizer.Redacted, address.Street);
        Assert.Equal(PersonalDataAnonymizer.Redacted, address.City);
        Assert.Null(address.HouseNumber);
        Assert.Equal("CH", address.Country);
    }

    [Fact]
    public void ExportArchive_ContainsTheCsvFilesAndNeutralisesFormulas()
    {
        var dossier = new SubjectDossierDto(
            "schema",
            ["nLPD"],
            DateTime.UtcNow,
            "contact",
            Guid.NewGuid(),
            new SubjectDossierPersonalDataDto("=EVIL()", null, "O\"Neil, Jr", null, null, null, null, null, null, [new SubjectDossierAddressDto(Guid.NewGuid(), "billing", "Via", null, "6900", "Lugano", null, "CH")]),
            new SubjectDossierCommercialRecordsDto([
                new SubjectDossierInvoiceDto(Guid.NewGuid(), "INV-1", new DateOnly(2026, 1, 2), new DateOnly(2026, 2, 2), 10m, 1m, 11m, "CHF", "paid"),
                new SubjectDossierInvoiceDto(Guid.NewGuid(), "INV-2", new DateOnly(2026, 1, 3), null, 1m, 0m, 1m, "CHF", "open"),
            ]));

        var bytes = DataSubjectExportArchive.Create(dossier);
        using var zip = new ZipArchive(new MemoryStream(bytes));
        var contacts = Read(zip, "contacts.csv");

        Assert.Equal(["contact_addresses.csv", "contacts.csv", "export.json", "invoices.csv"], [.. zip.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal)]);
        Assert.Contains("'=EVIL()", contacts, StringComparison.Ordinal);
        Assert.Contains("\"O\"\"Neil, Jr\"", contacts, StringComparison.Ordinal);
        Assert.Contains("INV-2", Read(zip, "invoices.csv"), StringComparison.Ordinal);
        Assert.Contains("Lugano", Read(zip, "contact_addresses.csv"), StringComparison.Ordinal);
        Assert.Equal("application/zip", DataSubjectExportArchive.ContentType);
        Assert.Throws<ArgumentNullException>(() => DataSubjectExportArchive.Create(null!));
    }

    [Fact]
    public void PrivacyJson_ConvertsValuesToElements()
    {
        Assert.Equal(JsonValueKind.Null, PrivacyJson.ToElement(null).ValueKind);
        Assert.Equal(2, PrivacyJson.ToElement(new[] { 1, 2 }).GetArrayLength());
    }

    private static string Read(ZipArchive zip, string name)
    {
        using var reader = new StreamReader(zip.GetEntry(name)!.Open());
        return reader.ReadToEnd();
    }
}
