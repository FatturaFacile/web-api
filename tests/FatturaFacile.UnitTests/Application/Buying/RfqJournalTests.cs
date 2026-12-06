// <copyright file="RfqJournalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RfqJournalTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task NextNumber_TakesTheNextNumberOfTheRfqSeriesOfTheYear()
    {
        var number = await Journal().NextNumberAsync(2027, CancellationToken.None);

        Assert.Equal("RFQ-2027-0001", number);
        _harness.Sequence.Verify(s => s.NextAsync(DocumentTypes.Rfq, 2027, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RecordCreated_LogsTheCreationWithItsCounts()
    {
        var rfq = Guid.NewGuid();

        await Journal().RecordCreatedAsync(rfq, "RFQ-2026-0007", suppliers: 2, lines: 3, CancellationToken.None);

        var (type, id, name, payload) = Assert.Single(_harness.Events);
        Assert.Equal((DocumentTypes.Rfq, rfq, "created"), (type, id, name));
        Assert.Equal(("RFQ-2026-0007", 2, 3), (payload!["rfq_number"], payload["suppliers"], payload["lines"]));
    }

    private RfqJournal Journal() => _harness.Service<RfqJournal>();
}
