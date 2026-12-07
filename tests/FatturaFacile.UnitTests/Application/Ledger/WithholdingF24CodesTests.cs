// <copyright file="WithholdingF24CodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingF24CodesTests
{
    [Theory]
    [InlineData("RT01")]
    [InlineData("RT02")]
    [InlineData("rt01")]
    public void For_IncomeTaxWithholdingsUseTheAutonomousWorkCode(string type) =>
        Assert.Equal(WithholdingF24Codes.AutonomousWork, WithholdingF24Codes.For(type));

    [Theory]
    [InlineData("RT03")]
    [InlineData("RT04")]
    [InlineData("RT05")]
    [InlineData("RT06")]
    [InlineData(null)]
    public void For_ContributionsHaveNoF24Code(string? type) =>
        Assert.Null(WithholdingF24Codes.For(type));
}
