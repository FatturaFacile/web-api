// <copyright file="EmailAddressTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Domain.ValueObjects;

public sealed class EmailAddressTests
{
    [Fact]
    public void TryCreate_ValidAddress_NormalizesToTrimmedLowerCase()
    {
        var ok = EmailAddress.TryCreate("  John.Doe@Example.COM ", out var email);

        Assert.True(ok);
        Assert.NotNull(email);
        Assert.Equal("john.doe@example.com", email.Value);
        Assert.Equal("john.doe@example.com", email.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("no-at-sign.example.com")]
    [InlineData("@example.com")]
    [InlineData("a@b@example.com")]
    [InlineData("john doe@example.com")]
    [InlineData("john@localhost")]
    [InlineData("john@.example")]
    [InlineData("john@example.com.")]
    public void TryCreate_InvalidAddress_ReturnsFalse(string? value)
    {
        var ok = EmailAddress.TryCreate(value, out var email);

        Assert.False(ok);
        Assert.Null(email);
    }

    [Fact]
    public void TryCreate_AddressAtMaxLength_IsAccepted()
    {
        var value = new string('a', EmailAddress.MaxLength - 4) + "@b.c";

        Assert.True(EmailAddress.TryCreate(value, out var email));
        Assert.Equal(EmailAddress.MaxLength, email!.Value.Length);
    }

    [Fact]
    public void TryCreate_AddressOverMaxLength_IsRejected()
    {
        var value = new string('a', EmailAddress.MaxLength - 3) + "@b.c";

        Assert.False(EmailAddress.TryCreate(value, out _));
    }

    [Fact]
    public void Create_ValidAddress_ReturnsValueObject()
    {
        var email = EmailAddress.Create("USER@example.org");

        Assert.Equal("user@example.org", email.Value);
        Assert.Equal(EmailAddress.Create("user@example.org"), email);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-an-email")]
    public void Create_InvalidAddress_ThrowsBusinessRuleViolation(string? value)
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => EmailAddress.Create(value));

        Assert.Equal("invalid_email", exception.Code);
    }
}
