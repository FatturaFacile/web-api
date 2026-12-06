// <copyright file="GetGrIrClosingQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetGrIrClosingQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public GetGrIrClosingQueryHandlerTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheClosingWithItsLines()
    {
        var (_, line) = _data.AddLine();
        var run = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));
        _ = _data.AddRunLine(run, line, 4m);
        var other = _data.AddRun("2026-10", 0m, new DateOnly(2026, 10, 31));
        _ = _data.AddRunLine(other, line, 1m);

        var dto = await _harness.Send(new GetGrIrClosingQuery(run.Id));

        Assert.Equal("2026-11", dto.PeriodKey);
        Assert.Equal("4.0000", Assert.Single(dto.Lines!).OpenQuantity);
    }

    [Fact]
    public async Task Handle_AnUnknownClosingIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetGrIrClosingQuery(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetGrIrClosingQuery, GrIrClosingRunDto>().Handle(null!, CancellationToken.None));
}
