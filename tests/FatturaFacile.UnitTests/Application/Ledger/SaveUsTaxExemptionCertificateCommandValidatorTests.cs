// <copyright file="SaveUsTaxExemptionCertificateCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxExemptionCertificateCommandValidatorTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var result = await Validator().ValidateAsync(Valid(_harness.AddContact().Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfACreation()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxExemptionCertificateCommand());

        Assert.Equal(["certificate_number", "contact_id", "issued_on", "state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownContactAndABadState()
    {
        var result = await Validator().ValidateAsync(Valid(Guid.NewGuid()) with { State = Some<string?>("C1") });

        Assert.Equal(["contact_id", "state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownJurisdictionButAcceptsAKnownOne()
    {
        var contact = _harness.AddContact().Id;
        var jurisdiction = _harness.AddJurisdiction();

        var unknown = await Validator().ValidateAsync(Valid(contact) with { JurisdictionId = Some<Guid?>(Guid.NewGuid()) });
        var known = await Validator().ValidateAsync(Valid(contact) with { JurisdictionId = Some<Guid?>(jurisdiction.Id) });
        var none = await Validator().ValidateAsync(Valid(contact) with { JurisdictionId = Some<Guid?>(null) });

        Assert.Equal(["jurisdiction_id"], Names(unknown));
        Assert.True(known.IsValid);
        Assert.True(none.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsAnExpiryBeforeTheIssueDayOnCreation()
    {
        var contact = _harness.AddContact().Id;

        var before = await Validator().ValidateAsync(Valid(contact) with { ExpiresOn = Some<DateOnly?>(new DateOnly(2025, 12, 31)) });
        var same = await Validator().ValidateAsync(Valid(contact) with { ExpiresOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)) });

        Assert.Equal(["expires_on"], Names(before));
        Assert.True(same.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsALongNumberAnUnknownReasonAndLongNotes()
    {
        var result = await Validator().ValidateAsync(Valid(_harness.AddContact().Id) with
        {
            CertificateNumber = Some<string?>(new string('n', 61)),
            Reason = Some<string?>("gift"),
            Notes = Some<string?>(new string('t', 256)),
        });

        Assert.Equal(["certificate_number", "notes", "reason"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTheLongestTextsAndAKnownReason()
    {
        var result = await Validator().ValidateAsync(Valid(_harness.AddContact().Id) with
        {
            CertificateNumber = Some<string?>(new string('n', 60)),
            Reason = Some<string?>("manufacturing"),
            Notes = Some<string?>(new string('t', 255)),
            IsActive = Some<bool?>(true),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAnUpdateWithoutFieldsAndDoesNotCompareThePeriods()
    {
        var empty = await Validator().ValidateAsync(new SaveUsTaxExemptionCertificateCommand(Guid.NewGuid()));
        var periods = await Validator().ValidateAsync(new SaveUsTaxExemptionCertificateCommand(Guid.NewGuid()) { IssuedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)), ExpiresOn = Some<DateOnly?>(new DateOnly(2025, 1, 1)) });

        Assert.True(empty.IsValid);
        Assert.True(periods.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateRejectsNullFields()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxExemptionCertificateCommand(Guid.NewGuid())
        {
            CertificateNumber = Some<string?>(null),
            IssuedOn = Some<DateOnly?>(null),
            IsActive = Some<bool?>(null),
            Reason = Some<string?>(null),
        });

        Assert.Equal(["certificate_number", "is_active", "issued_on", "reason"], Names(result));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUsTaxExemptionCertificateCommand Valid(Guid contact) => new()
    {
        ContactId = Some<Guid?>(contact),
        State = Some<string?>("CA"),
        CertificateNumber = Some<string?>("CERT-1"),
        IssuedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
    };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private SaveUsTaxExemptionCertificateCommandValidator Validator() => new(_harness.Contacts, _harness.Jurisdictions);
}
