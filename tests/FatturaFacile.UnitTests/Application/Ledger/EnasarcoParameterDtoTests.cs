// <copyright file="EnasarcoParameterDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class EnasarcoParameterDtoTests
{
    [Fact]
    public void From_FormatsTheFiguresWithTwoDecimals()
    {
        var parameter = new EnasarcoHarness().AddParameter(2026, "multi_mandate", 17.5m, 50m, 30000m);

        var dto = EnasarcoParameterDto.From(parameter);

        Assert.Equal((parameter.Id, 2026, "multi_mandate", "17.50", "50.00", "30000.00", "0.00", "Test circular"), (dto.Id, dto.Year, dto.AgentType, dto.RatePercent, dto.AgentSharePercent, dto.AnnualCeiling, dto.MinimumContribution, dto.Source));
    }

    [Fact]
    public void From_RejectsMissingParameters() =>
        Assert.Throws<ArgumentNullException>(() => EnasarcoParameterDto.From(null!));
}
