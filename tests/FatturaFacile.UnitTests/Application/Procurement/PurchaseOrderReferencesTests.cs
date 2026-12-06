// <copyright file="PurchaseOrderReferencesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderReferencesTests
{
    [Fact]
    public void TokenLengths_MatchTheContract() =>
        Assert.Equal((8, 6), (PurchaseOrderReferences.DispatchTokenLength, PurchaseOrderReferences.ReminderTokenLength));

    [Theory]
    [InlineData("email", "EMAIL")]
    [InlineData("Peppol", "PEPPOL")]
    [InlineData("pdf", "PDF")]
    public void Dispatch_PrefixesTheUpperCaseChannelAndEndsWithAnEightDigitHexToken(string channel, string prefix)
    {
        var reference = PurchaseOrderReferences.Dispatch(channel, "PO-1");

        Assert.Matches("^" + prefix + "-PO-1-[0-9A-F]{8}$", reference);
    }

    [Fact]
    public void Reminder_NamesTheOrderTheLevelAndASixDigitHexToken()
    {
        var reference = PurchaseOrderReferences.Reminder("PO-1", 3);

        Assert.Matches("^REM-PO-1-3-[0-9A-F]{6}$", reference);
    }

    [Fact]
    public void References_AreRandom()
    {
        var dispatches = Enumerable.Range(0, 40).Select(_ => PurchaseOrderReferences.Dispatch("email", "PO-1")).Distinct(StringComparer.Ordinal).Count();
        var reminders = Enumerable.Range(0, 40).Select(_ => PurchaseOrderReferences.Reminder("PO-1", 1)).Distinct(StringComparer.Ordinal).Count();

        Assert.True(dispatches > 35);
        Assert.True(reminders > 30);
        Assert.All(PurchaseOrderReferences.Dispatch("email", "PO-1"), c => Assert.True(char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c) || c == '-'));
    }

    [Fact]
    public void Dispatch_RejectsABlankChannelOrOrderNumber()
    {
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderReferences.Dispatch(null!, "PO-1"));
        Assert.ThrowsAny<ArgumentException>(() => PurchaseOrderReferences.Dispatch(" ", "PO-1"));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderReferences.Dispatch("email", null!));
        Assert.ThrowsAny<ArgumentException>(() => PurchaseOrderReferences.Dispatch("email", string.Empty));
    }

    [Fact]
    public void Reminder_RejectsABlankOrderNumber()
    {
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderReferences.Reminder(null!, 1));
        Assert.ThrowsAny<ArgumentException>(() => PurchaseOrderReferences.Reminder("  ", 1));
    }
}
