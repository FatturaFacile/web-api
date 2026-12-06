// <copyright file="ListSupplierEvaluationsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSupplierEvaluationsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheLatestPeriodFirst()
    {
        var supplier = _harness.AddSupplier();
        var early = AddEvaluation(supplier.Id, "2026-01-01", "2026-03-31", SupplierRatings.B);
        var late = AddEvaluation(supplier.Id, "2026-04-01", "2026-06-30", SupplierRatings.A);

        var result = await _harness.Send(new ListSupplierEvaluationsQuery(GridRequest.Default, null));

        Assert.Equal([late.Id, early.Id], result.Page!.Items.Select(e => e.Id));
        Assert.Equal(SupplierRatings.A, result.Page.Items[0].OverallRating);
        Assert.Equal("90.00", result.Page.Items[0].OnTimeDeliveryRate);
    }

    [Fact]
    public async Task Handle_FiltersBySupplier()
    {
        var first = _harness.AddSupplier("S1", "One");
        var second = _harness.AddSupplier("S2", "Two");
        _ = AddEvaluation(first.Id, "2026-01-01", "2026-03-31", SupplierRatings.B);
        var kept = AddEvaluation(second.Id, "2026-01-01", "2026-03-31", SupplierRatings.C);

        var filtered = await _harness.Send(new ListSupplierEvaluationsQuery(GridRequest.Default, second.Id));
        var unknown = await _harness.Send(new ListSupplierEvaluationsQuery(GridRequest.Default, Guid.Empty));

        Assert.Equal(kept.Id, Assert.Single(filtered.Page!.Items).Id);
        Assert.Empty(unknown.Page!.Items);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListSupplierEvaluationsQuery, GridResult<SupplierEvaluationDto>>().Handle(null!, CancellationToken.None));

    private SupplierEvaluation AddEvaluation(Guid supplierId, string from, string to, string rating)
    {
        var evaluation = new SupplierEvaluation(supplierId, Guid.NewGuid(), TestDays.Of(from), TestDays.Of(to));
        evaluation.AssignTenant(_harness.Tenant);
        evaluation.Conclude(90m, 80m, 70m, rating, isApprovedVendor: true, comments: null);
        _harness.Repository<SupplierEvaluation>().Items.Add(evaluation);
        return evaluation;
    }
}
