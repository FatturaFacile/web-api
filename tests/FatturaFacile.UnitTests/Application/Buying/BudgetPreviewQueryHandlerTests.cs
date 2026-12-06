// <copyright file="BudgetPreviewQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class BudgetPreviewQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Preview_SumsTheLinesPerCostCenterAndAsksTheGateway()
    {
        var (header, lineCenter, excluded) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var query = new BudgetPreviewQuery
        {
            CostCenterId = new Optional<Guid?>(header),
            Currency = new Optional<string?>("CHF"),
            FiscalYear = new Optional<int?>(2027),
            ExcludeRequisitionId = new Optional<Guid?>(excluded),
            Lines = Lines(Line(2m, 10.005m), Line(1m, 5m), Line(3m, 1m, lineCenter)),
        };

        var check = await _harness.Send(query);

        Assert.Equal(("CHF", 2027, 28.01m), (check.Currency, check.FiscalYear, check.RequestedAmount));
        _harness.Budget.Verify(b => b.CheckAsync(It.Is<IReadOnlyDictionary<string, decimal>>(d => d.Count == 2 && d[header.ToString()] == 25.01m && d[lineCenter.ToString()] == 3m), "CHF", 2027, excluded, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Preview_DefaultsTheCurrencyAndTheFiscalYear()
    {
        var query = new BudgetPreviewQuery { CostCenterId = new Optional<Guid?>(Guid.NewGuid()), Lines = Lines(Line(1m, 10m)) };

        var check = await _harness.Send(query);

        Assert.Equal(("EUR", 2026), (check.Currency, check.FiscalYear));
        _harness.Budget.Verify(b => b.CheckAsync(It.IsAny<IReadOnlyDictionary<string, decimal>>(), "EUR", 2026, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Preview_ALineWithoutACostCenterOnTheLineOrTheHeaderIsRefused()
    {
        var query = new BudgetPreviewQuery { Lines = Lines(Line(1m, 10m)) };

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(query));

        Assert.Equal(BudgetPreviewQueryHandler.CostCenterRequiredCode, error.Code);
        _harness.Budget.Verify(b => b.CheckAsync(It.IsAny<IReadOnlyDictionary<string, decimal>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<BudgetPreviewQuery, RequisitionBudgetCheck>().Handle(null!, CancellationToken.None));

    private static Optional<IReadOnlyList<RequisitionLineInput>?> Lines(params RequisitionLineInput[] inputs) => new(inputs);

    private static RequisitionLineInput Line(decimal quantity, decimal unitPrice, Guid? costCenter = null) =>
        new(null, null, null, null, "Item", quantity, "PCS", unitPrice, costCenter, null);
}
