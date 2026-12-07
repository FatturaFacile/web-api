// <copyright file="PayWithholdingSettlementCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayWithholdingSettlementCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAPaymentDate()
    {
        var result = await new PayWithholdingSettlementCommandValidator().ValidateAsync(new PayWithholdingSettlementCommand(Guid.NewGuid()) { PaymentDate = new DateOnly(2026, 4, 16) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresThePaymentDate()
    {
        var result = await new PayWithholdingSettlementCommandValidator().ValidateAsync(new PayWithholdingSettlementCommand(Guid.NewGuid()));

        Assert.Equal(["payment_date"], result.Errors.Select(e => e.PropertyName));
    }
}
