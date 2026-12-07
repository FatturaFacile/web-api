// <copyright file="Us1099RecipientDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Us1099RecipientDtoTests
{
    [Fact]
    public void From_ReturnsTheLastFourDigitsAndNeverTheNumber()
    {
        var contact = Guid.NewGuid();
        var recipient = new Us1099Recipient("Acme");
        recipient.LinkContact(contact);
        recipient.Revise("Acme", "Acme LLC", "ssn", "1099-MISC", isExempt: true, new DateOnly(2026, 1, 5));
        recipient.Relocate("1 Main St", "Austin", "tx", "78701");
        recipient.SetTin("123-45-6789", text => "enc(" + text + ")");

        var dto = Us1099RecipientDto.From(recipient);

        Assert.Equal((recipient.Id, contact, "Acme", "Acme LLC", "ssn", "6789"), (dto.Id, dto.ContactId, dto.Name, dto.BusinessName, dto.TinType, dto.TinLast4));
        Assert.Equal(("1 Main St", "Austin", "TX", "78701", "1099-MISC", true, "2026-01-05"), (dto.AddressLine, dto.City, dto.State, dto.Zip, dto.DefaultForm, dto.IsExempt, dto.W9ReceivedOn));
        Assert.DoesNotContain("enc(", dto.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void From_LeavesTheUnsetFieldsNull()
    {
        var dto = Us1099RecipientDto.From(new Us1099Recipient("Acme"));

        Assert.Equal((null, null, null, null, null, null, null), (dto.ContactId, dto.BusinessName, dto.TinLast4, dto.AddressLine, dto.State, dto.Zip, dto.W9ReceivedOn));
        Assert.Equal(("ein", "1099-NEC", false), (dto.TinType, dto.DefaultForm, dto.IsExempt));
    }

    [Fact]
    public void From_RejectsAMissingRecipient() =>
        Assert.Throws<ArgumentNullException>(() => Us1099RecipientDto.From(null!));
}
