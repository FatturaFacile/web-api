// <copyright file="GetFinancialRatiosQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetFinancialRatiosQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_ComputesTheRatiosOfTheFiscalYear()
    {
        _harness.Classify();
        _harness.SeedYear();

        var ratios = await Handler().Handle(new GetFinancialRatiosQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal((_harness.Year.Id, "16.0000"), (ratios.FiscalYearId, ratios.Liquidity["current_ratio"]));
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownYear() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetFinancialRatiosQuery { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetFinancialRatiosQueryHandler Handler() => new(_harness.Calendar, _harness.Ratios);
}
