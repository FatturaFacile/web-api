// <copyright file="PayableHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PayableHelpersTests
{
    [Theory]
    [InlineData("2026-03-05", 2026, 3, 5)]
    [InlineData(" 2026-12-31 ", 2026, 12, 31)]
    public void Day_ParsesDates(string value, int year, int month, int day) =>
        Assert.Equal(new DateOnly(year, month, day), PayableInputs.Day(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("soon")]
    public void Day_RejectsWhatIsNotADate(string? value) => Assert.Null(PayableInputs.Day(value));

    [Fact]
    public void Id_AcceptsOnlyTheHyphenatedForm()
    {
        var id = Guid.NewGuid();

        Assert.Equal(id, PayableInputs.Id(" " + id.ToString("D") + " "));
        Assert.Null(PayableInputs.Id(id.ToString("N")));
        Assert.Null(PayableInputs.Id("abc"));
        Assert.Null(PayableInputs.Id(null));
    }

    [Theory]
    [InlineData("1", true, true)]
    [InlineData("TRUE", true, true)]
    [InlineData("0", true, false)]
    [InlineData(" False ", true, false)]
    [InlineData("maybe", false, null)]
    [InlineData(null, false, null)]
    public void Flag_AndIsBoolean_ReadTheBooleanSpellings(string? value, bool isBoolean, bool? flag)
    {
        Assert.Equal(isBoolean, PayableInputs.IsBoolean(value));
        Assert.Equal(flag, PayableInputs.Flag(value));
    }

    [Theory]
    [InlineData("  text ", "text")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void Text_TrimsAndTreatsBlankAsMissing(string? value, string? expected) => Assert.Equal(expected, PayableInputs.Text(value));

    [Theory]
    [InlineData("12", 12)]
    [InlineData(" -3 ", -3)]
    [InlineData("1.5", null)]
    [InlineData("x", null)]
    [InlineData(null, null)]
    public void Number_ParsesIntegers(string? value, int? expected) => Assert.Equal(expected, PayableInputs.Number(value));

    [Fact]
    public void Amounts_RoundToTheCent()
    {
        Assert.Equal(0.3m, PayableAmounts.Add(0.1m, 0.2m));
        Assert.Equal(0.1m, PayableAmounts.Subtract(0.3m, 0.2m));
        Assert.Equal("12.50", PayableAmounts.Text(12.5m));
        Assert.Equal("2026-12-01T09:00:00+00:00", PayableAmounts.Instant(new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Unspecified)));
        Assert.Equal("2026-12-01T09:00:00+00:00", PayableAmounts.Instant(new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Errors_CarryTheirCodesAndParameters()
    {
        Assert.Equal(PayableErrors.OpenItemNotFound, PayableErrors.ItemNotFound().Code);
        Assert.Equal(PayableErrors.PaymentRunNotFound, PayableErrors.RunNotFound().Code);
        Assert.Equal(PayableErrors.OpenItemAlreadyHeld, PayableErrors.AlreadyHeld("blocked").Code);
        Assert.Equal(PayableErrors.OpenItemSettled, PayableErrors.Settled().Code);
        Assert.Equal(PayableErrors.OpenItemNotHeld, PayableErrors.NotHeld().Code);
        Assert.Equal(PayableErrors.NoItemsMatch, PayableErrors.NoItems().Code);
        Assert.Equal(PayableErrors.RunStatusInvalid, PayableErrors.StatusInvalid("draft").Code);
        Assert.Equal(PayableErrors.RunNotAuthorized, PayableErrors.NotAuthorized("draft").Code);
        Assert.Equal(PayableErrors.RunContainsHeldItems, PayableErrors.HeldItems("A, B").Code);
        Assert.Equal(PayableErrors.RunContainsUnapprovedInvoices, PayableErrors.UnapprovedInvoices("A").Code);
        Assert.Equal(PayableErrors.RunItemChanged, PayableErrors.ItemChanged("A").Code);
        Assert.Equal(PayableErrors.SegregationOfDuties, PayableErrors.Segregation().Code);
        Assert.Contains("blocked", PayableErrors.AlreadyHeld("blocked").Message, StringComparison.Ordinal);
    }
}
