// <copyright file="FiscalHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Fiscal;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Fiscal;

public sealed class FiscalHandlersTests
{
    private const string ValidVat = "00743110157";
    private const string ValidUid = "CHE-116.281.710";
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IFiscalRegistryLookup> _lookup = new();

    public FiscalHandlersTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Fact]
    public async Task FormatLookup_NormalizesAndChecksTheIdentifier()
    {
        var lookup = new FormatFiscalRegistryLookup();

        var valid = await lookup.LookupAsync("IT", "vat", "IT " + ValidVat, CancellationToken.None);
        var invalid = await lookup.LookupAsync("CH", "uid", "CHE-1", CancellationToken.None);

        Assert.True(valid.ValidFormat);
        Assert.True(valid.Verified);
        Assert.Equal("IT" + ValidVat, valid.Identifier);
        Assert.Equal(FormatFiscalRegistryLookup.SourceName, valid.Source);
        Assert.False(invalid.ValidFormat);
        Assert.False(invalid.Verified);
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookup.LookupAsync(null!, "vat", "x", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookup.LookupAsync("IT", null!, "x", CancellationToken.None));
    }

    [Fact]
    public async Task LookupQuery_PrefersTheVatNumberThenTheUidNumber()
    {
        var result = new FiscalLookupResult("IT", "vat", "x", ValidFormat: true, Verified: true, "s");
        _lookup.Setup(l => l.LookupAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var handler = new FiscalLookupQueryHandler(_lookup.Object);

        _ = await handler.Handle(new FiscalLookupQuery(" it ", "V1", "U1"), CancellationToken.None);
        _ = await handler.Handle(new FiscalLookupQuery("ch", " ", "U2"), CancellationToken.None);

        _lookup.Verify(l => l.LookupAsync("IT", FiscalLookupQueryHandler.VatType, "V1", It.IsAny<CancellationToken>()), Times.Once);
        _lookup.Verify(l => l.LookupAsync("CH", FiscalLookupQueryHandler.UidType, "U2", It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task LookupValidator_AppliesTheFormRequestRules()
    {
        var validator = new FiscalLookupQueryValidator();

        var missing = await validator.ValidateAsync(new FiscalLookupQuery(string.Empty, null, null));
        var badCountry = await validator.ValidateAsync(new FiscalLookupQuery("DE", "V", null));
        var tooLong = await validator.ValidateAsync(new FiscalLookupQuery("it", new string('1', 31), new string('2', 31)));
        var ok = await validator.ValidateAsync(new FiscalLookupQuery("ch", null, "U1"));
        var okVat = await validator.ValidateAsync(new FiscalLookupQuery("IT", "V1", null));

        Assert.Equal(["country", "uid_number", "vat_number"], missing.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
        Assert.Equal(["country"], badCountry.Errors.Select(e => e.PropertyName));
        Assert.Equal(["uid_number", "vat_number"], tooLong.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(ok.IsValid);
        Assert.True(okVat.IsValid);
    }

    [Fact]
    public async Task LookupValidator_NullCountry_IsAValidationErrorNotAnException()
    {
        var validator = new FiscalLookupQueryValidator();

        var result = await validator.ValidateAsync(new FiscalLookupQuery(null, "V1", null));

        Assert.False(result.IsValid);
        Assert.Equal(["country"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("The country field is required.", result.Errors.Single().ErrorMessage);
    }

    [Fact]
    public async Task Verify_ItalianContact_UsesTheVatNumberAndStampsTheVerification()
    {
        var contact = Contact("Acme", country: "IT");
        contact.SetFiscalIdentifiers(ValidVat, null, ValidUid, null);
        _contacts.Items.Add(contact);

        var dto = await CreateVerifyHandler(new FormatFiscalRegistryLookup()).Handle(new VerifyContactFiscalCommand(contact.Id), CancellationToken.None);

        Assert.True(dto.Lookup.ValidFormat);
        Assert.Equal("vat", dto.Lookup.IdentifierType);
        Assert.Equal(Now, dto.FiscalVerifiedAt);
        Assert.Equal("format_check", dto.FiscalVerificationSource);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Verify_SwissContact_UsesTheUidNumberThenFallsBackToTheVatNumber()
    {
        var withUid = Contact("Uid", country: "CH");
        withUid.SetFiscalIdentifiers("CHE-000.000.000", null, ValidUid, null);
        var withVat = Contact("Vat", country: "CH");
        withVat.SetFiscalIdentifiers(ValidUid + " MWST", null, null, null);
        _contacts.Items.Add(withUid);
        _contacts.Items.Add(withVat);
        var handler = CreateVerifyHandler(new FormatFiscalRegistryLookup());

        var first = await handler.Handle(new VerifyContactFiscalCommand(withUid.Id), CancellationToken.None);
        var second = await handler.Handle(new VerifyContactFiscalCommand(withVat.Id), CancellationToken.None);

        Assert.Equal("uid", first.Lookup.IdentifierType);
        Assert.True(first.Lookup.ValidFormat);
        Assert.Equal("vat", second.Lookup.IdentifierType);
        Assert.True(second.Lookup.ValidFormat);
    }

    [Fact]
    public async Task Verify_InvalidFormat_DoesNotStampOrSave()
    {
        var contact = Contact("Acme", country: "IT");
        contact.SetFiscalIdentifiers("123", null, null, null);
        _contacts.Items.Add(contact);

        var dto = await CreateVerifyHandler(new FormatFiscalRegistryLookup()).Handle(new VerifyContactFiscalCommand(contact.Id), CancellationToken.None);

        Assert.False(dto.Lookup.ValidFormat);
        Assert.Null(dto.FiscalVerifiedAt);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verify_RejectsUnsupportedCountriesMissingIdentifiersAndUnknownContacts()
    {
        var german = Contact("De", country: "DE");
        var empty = Contact("Empty", country: "IT");
        _contacts.Items.Add(german);
        _contacts.Items.Add(empty);
        var handler = CreateVerifyHandler(new FormatFiscalRegistryLookup());

        var country = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new VerifyContactFiscalCommand(german.Id), CancellationToken.None));
        var identifier = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new VerifyContactFiscalCommand(empty.Id), CancellationToken.None));

        Assert.Equal(VerifyContactFiscalCommandHandler.UnsupportedCountryCode, country.Code);
        Assert.Equal(VerifyContactFiscalCommandHandler.MissingIdentifierCode, identifier.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new VerifyContactFiscalCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private VerifyContactFiscalCommandHandler CreateVerifyHandler(IFiscalRegistryLookup lookup) =>
        new(_contacts, lookup, _clock.Object, _unitOfWork.Object);
}
