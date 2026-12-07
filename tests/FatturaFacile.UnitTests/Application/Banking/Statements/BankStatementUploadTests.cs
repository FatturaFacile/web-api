// <copyright file="BankStatementUploadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankStatementUploadTests
{
    [Theory]
    [InlineData("1", true, true)]
    [InlineData(" TRUE ", true, true)]
    [InlineData("on", true, true)]
    [InlineData("0", false, true)]
    [InlineData("False", false, true)]
    [InlineData("off", false, true)]
    [InlineData("maybe", false, false)]
    [InlineData(null, false, false)]
    public void TryReadFlag_ParsesTheBooleanTexts(string? raw, bool expected, bool valid)
    {
        Assert.Equal(valid, BankStatementUpload.TryReadFlag(raw, out var value));
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("0", false)]
    [InlineData("garbage", true)]
    public void ShouldReconcile_DefaultsToTrue(string? flag, bool expected) =>
        Assert.Equal(expected, BankStatementUpload.ShouldReconcile(new ImportBankStatementCommand("a.xml", "<a/>", flag)));

    [Fact]
    public void ShouldReconcile_RejectsNull() => Assert.Throws<ArgumentNullException>(() => BankStatementUpload.ShouldReconcile(null!));
}
