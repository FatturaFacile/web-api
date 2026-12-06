// <copyright file="DeclarationOfIntentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DeclarationOfIntentTests
{
    [Fact]
    public void New_CopiesTheTermsAndStartsUnconsumed()
    {
        var contact = Guid.NewGuid();

        var declaration = new DeclarationOfIntent(Terms() with { ContactId = contact, ProtocolNumber = " 12345678901234567-000001 ", Notes = "n" });

        Assert.Equal((contact, "received", "12345678901234567-000001", 2026, 1000m, "n"), (declaration.ContactId, declaration.Direction, declaration.ProtocolNumber, declaration.Year, declaration.PlafondAmount, declaration.Notes));
        Assert.Equal((0m, 1000m), (declaration.ConsumedAmount, declaration.ResidualAmount));
        Assert.Null(declaration.RevokedAt);
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var tenant = Guid.NewGuid();
        var declaration = new DeclarationOfIntent(Terms());

        declaration.AssignTenant(tenant);

        Assert.Equal(tenant, declaration.TenantId);
    }

    [Theory]
    [InlineData("bogus", "12345678901234567-000001")]
    [InlineData("received", " ")]
    [InlineData("received", "1234567890123456789012345678901")]
    public void New_RefusesAnInvalidDirectionOrProtocol(string direction, string protocol) =>
        Assert.Throws<ArgumentException>(() => new DeclarationOfIntent(Terms() with { Direction = direction, ProtocolNumber = protocol }));

    [Fact]
    public void New_RefusesAReversedPeriodOrLongNotes()
    {
        Assert.Throws<ArgumentException>(() => new DeclarationOfIntent(Terms() with { ValidTo = new DateOnly(2025, 12, 31) }));
        Assert.Throws<ArgumentException>(() => new DeclarationOfIntent(Terms() with { Notes = new string('n', 2001) }));
    }

    [Theory]
    [InlineData(1999, 1000)]
    [InlineData(2101, 1000)]
    [InlineData(2026, 0)]
    [InlineData(2026, -5)]
    public void New_RefusesAYearOrCeilingOutOfRange(int year, int ceiling) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeclarationOfIntent(Terms() with { Year = year, PlafondAmount = ceiling }));

    [Fact]
    public void New_NullTerms_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new DeclarationOfIntent(null!));

    [Fact]
    public void Describe_RewritesTheTerms_AndRefusesACeilingBelowTheConsumedAmount()
    {
        var declaration = new DeclarationOfIntent(Terms());
        declaration.Consume(400m);

        declaration.Describe(Terms() with { PlafondAmount = 400m, Direction = "issued" });
        var error = Assert.Throws<BusinessRuleViolationException>(() => declaration.Describe(Terms() with { PlafondAmount = 399.99m }));

        Assert.Equal(("issued", 400m, 0m), (declaration.Direction, declaration.PlafondAmount, declaration.ResidualAmount));
        Assert.Equal(DeclarationOfIntent.PlafondBelowConsumedCode, error.Code);
    }

    [Fact]
    public void Consume_AddsToTheConsumedAmount_UpToTheCeiling()
    {
        var declaration = new DeclarationOfIntent(Terms());

        declaration.Consume(600m);
        declaration.Consume(400m);
        var error = Assert.Throws<BusinessRuleViolationException>(() => declaration.Consume(0.01m));

        Assert.Equal((1000m, 0m), (declaration.ConsumedAmount, declaration.ResidualAmount));
        Assert.Equal("declaration_of_intent_exhausted", error.Code);
        Assert.Throws<ArgumentOutOfRangeException>(() => declaration.Consume(0m));
    }

    [Fact]
    public void Revoke_RecordsTheTimeAndTheReason()
    {
        var declaration = new DeclarationOfIntent(Terms());
        var at = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);

        declaration.Revoke(at, "withdrawn");

        Assert.Equal((at, "withdrawn"), (declaration.RevokedAt, declaration.RevocationReason));
        Assert.Throws<ArgumentException>(() => declaration.Revoke(at, " "));
    }

    [Fact]
    public void EnsureDeletable_RefusesAConsumedDeclaration()
    {
        var declaration = new DeclarationOfIntent(Terms());
        declaration.EnsureDeletable();
        declaration.Consume(1m);

        var error = Assert.Throws<BusinessRuleViolationException>(declaration.EnsureDeletable);

        Assert.Equal(DeclarationOfIntent.ConsumedCode, error.Code);
    }

    [Theory]
    [InlineData("received", true)]
    [InlineData("issued", true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void Directions_AreReceivedOrIssued(string? direction, bool expected) =>
        Assert.Equal(expected, DeclarationDirections.IsValid(direction));

    private static DeclarationTerms Terms() => new(
        Guid.NewGuid(),
        DeclarationDirections.Received,
        "12345678901234567-000001",
        new DateOnly(2026, 1, 10),
        2026,
        1000m,
        new DateOnly(2026, 1, 1),
        new DateOnly(2026, 12, 31));
}
