// <copyright file="GetReconciliationQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetReconciliationQueryHandlerTests
{
    private readonly InMemoryRepository<ReconciliationRun> _runs = new();

    [Fact]
    public async Task Handle_ReturnsTheRun()
    {
        var run = new ReconciliationRun(ReconciliationTypes.SubledgerAr, Guid.NewGuid(), Guid.NewGuid(), ReconciliationTypes.Discrepancy, 100m, 90m, 10m, new DateTime(2026, 3, 31, 10, 0, 0, DateTimeKind.Utc), "Notes");
        _runs.Items.Add(run);

        var dto = await new GetReconciliationQueryHandler(_runs).Handle(new GetReconciliationQuery(run.Id), CancellationToken.None);

        Assert.Equal((run.Id, ReconciliationTypes.Discrepancy, 100m, 90m, 10m, "Notes"), (dto.Id, dto.Status, dto.GlBalance, dto.SubledgerBalance, dto.VarianceAmount, dto.Notes));
    }

    [Fact]
    public async Task Handle_AnUnknownRunIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetReconciliationQueryHandler(_runs).Handle(new GetReconciliationQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ReconciliationErrors.ReconciliationNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetReconciliationQueryHandler(_runs).Handle(null!, CancellationToken.None));
}
