// <copyright file="SwissVatRefusalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SwissVatRefusalsTests
{
    [Fact]
    public void TaxCodeMissing_IsANotFoundWithItsCode()
    {
        var error = SwissVatRefusals.TaxCodeMissing();

        Assert.Equal(SwissVatRefusals.TaxCodeNotFound, error.Code);
        Assert.Equal("swiss_vat_tax_code_not_found", SwissVatRefusals.TaxCodeNotFound);
    }

    [Fact]
    public void AdjustmentMissing_IsANotFoundWithItsCode() =>
        Assert.Equal("swiss_vat_adjustment_not_found", SwissVatRefusals.AdjustmentMissing().Code);

    [Fact]
    public void Locked_IsABusinessRuleViolationWithItsCode() =>
        Assert.Equal(SwissVatRefusals.AdjustmentLocked, SwissVatRefusals.Locked().Code);

    [Fact]
    public void Refuse_IsAValidationErrorOnTheField()
    {
        var error = SwissVatRefusals.Refuse("code", "taken");

        Assert.Equal(["code"], error.Errors.Keys);
        Assert.Equal(["taken"], error.Errors["code"]);
    }
}
