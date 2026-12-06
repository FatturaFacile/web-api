// <copyright file="DocumentNumberingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DocumentNumberingTests
{
    [Theory]
    [InlineData("quote", "QT-")]
    [InlineData("sales_order", "SO-")]
    [InlineData("delivery_note", "DDT-")]
    [InlineData("invoice", "INV-")]
    [InlineData("credit_note", "CN-")]
    [InlineData("proforma", "PF-")]
    [InlineData("sales_return", "RMA-")]
    [InlineData("self_invoice", "AF-")]
    [InlineData("work_order", "WOR-")]
    [InlineData("ab", "AB-")]
    public void DefaultPrefix_UsesTheConfiguredPrefixOrTheFirstThreeLetters(string type, string expected) =>
        Assert.Equal(expected, DocumentTypes.DefaultPrefix(type));

    [Fact]
    public void DefaultPrefix_BlankType_Throws() =>
        Assert.Throws<ArgumentException>(() => DocumentTypes.DefaultPrefix(" "));

    [Theory]
    [InlineData("QT-", 2026, 7, 4, "QT-2026-0007")]
    [InlineData("QT-", 2026, 12345, 4, "QT-2026-12345")]
    [InlineData("", 2026, 1, 6, "2026-000001")]
    public void FormatNumber_PadsTheSequentialNumber(string prefix, int year, int sequence, int padding, string expected) =>
        Assert.Equal(expected, DocumentTypes.FormatNumber(prefix, year, sequence, padding));

    [Fact]
    public void FormatNumber_NullPrefix_Throws() =>
        Assert.Throws<ArgumentNullException>(() => DocumentTypes.FormatNumber(null!, 2026, 1, 4));

    [Fact]
    public void DocumentSequence_HandsOutIncreasingNumbers()
    {
        var sequence = new DocumentSequence(DocumentTypes.Quote, 2026, "QT-", DocumentSequence.DefaultPadding);
        var tenant = Guid.NewGuid();

        sequence.AssignTenant(tenant);
        var first = sequence.TakeNext();
        var second = sequence.TakeNext();

        Assert.Equal((1, 2), (first, second));
        Assert.Equal(2, sequence.LastNumber);
        Assert.Equal(tenant, sequence.TenantId);
        Assert.Equal(("quote", 2026, "QT-", 4), (sequence.DocumentType, sequence.FiscalYear, sequence.Prefix, sequence.Padding));
    }

    [Fact]
    public void DocumentEvent_KeepsItsValues()
    {
        var document = Guid.NewGuid();
        var user = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        var entry = new DocumentEvent(" App\\Models\\Quote ", document, " created ", user, "{}");
        entry.AssignTenant(tenant);

        Assert.Equal("App\\Models\\Quote", entry.EventableType);
        Assert.Equal(document, entry.EventableId);
        Assert.Equal("created", entry.EventName);
        Assert.Equal(user, entry.UserId);
        Assert.Equal("{}", entry.Payload);
        Assert.Equal(tenant, entry.TenantId);
    }

    [Fact]
    public void DocumentEvent_BlankTypeOrName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new DocumentEvent(" ", Guid.NewGuid(), "created", null, null));
        Assert.Throws<ArgumentException>(() => new DocumentEvent("type", Guid.NewGuid(), " ", null, null));
    }
}
