// <copyright file="VatSettlementFiguresTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatSettlementFiguresTests
{
    [Fact]
    public void Defaults_AreAnEffectiveRegimeWithNothingToPay()
    {
        var figures = new VatSettlementFigures();

        Assert.Equal((VatPeriodicities.RegimeEffective, 0m, "[]", "[]", "[]", null), (figures.Regime, figures.PayableAmount, figures.RateBreakdownJson, figures.WarningsJson, figures.EstvBoxesJson, figures.PreviousSettlementId));
    }

    [Fact]
    public void With_KeepsTheOtherFigures()
    {
        var figures = new VatSettlementFigures { OutputVat = 5m };

        var changed = figures with { InputVat = 2m };

        Assert.Equal((5m, 2m), (changed.OutputVat, changed.InputVat));
    }
}
