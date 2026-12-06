// <copyright file="PreviewGrIrClosingQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PreviewGrIrClosingQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_PreviewsTheAccrualOfThePeriodWithoutSaving()
    {
        var data = new GrIrTestData(_harness);
        var (order, line) = data.AddLine(unitPrice: 10m);
        data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);

        var preview = await _harness.Send(new PreviewGrIrClosingQuery("2026-11"));

        Assert.Equal(("2026-11", "40.00", 1), (preview.PeriodKey, preview.TotalAmount, preview.LineCount));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<PreviewGrIrClosingQuery, GrIrClosingPreviewDto>().Handle(null!, CancellationToken.None));
}
