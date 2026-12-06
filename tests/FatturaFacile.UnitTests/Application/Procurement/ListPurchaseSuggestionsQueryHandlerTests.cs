// <copyright file="ListPurchaseSuggestionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListPurchaseSuggestionsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_OrdersByRequiredDayWithUndatedLast()
    {
        var undated = _harness.AddSuggestion("Undated");
        var late = _harness.AddSuggestion("Late", required: "2026-12-30");
        var early = _harness.AddSuggestion("Early", required: "2026-12-05");

        var result = await _harness.Send(new ListPurchaseSuggestionsQuery(GridRequest.Default, null));

        Assert.Equal([early.Id, late.Id, undated.Id], result.Page!.Items.Select(s => s.Id));
    }

    [Fact]
    public async Task Handle_FiltersByStatus()
    {
        var open = _harness.AddSuggestion("Open");
        var dismissed = _harness.AddSuggestion("Dismissed");
        dismissed.Dismiss();

        var onlyOpen = await _harness.Send(new ListPurchaseSuggestionsQuery(GridRequest.Default, " open "));
        var onlyDismissed = await _harness.Send(new ListPurchaseSuggestionsQuery(GridRequest.Default, "dismissed"));
        var blank = await _harness.Send(new ListPurchaseSuggestionsQuery(GridRequest.Default, " "));

        Assert.Equal(open.Id, Assert.Single(onlyOpen.Page!.Items).Id);
        Assert.Equal(dismissed.Id, Assert.Single(onlyDismissed.Page!.Items).Id);
        Assert.Equal(2, blank.Page!.Items.Count);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListPurchaseSuggestionsQuery, GridResult<PurchaseSuggestionDto>>().Handle(null!, CancellationToken.None));
}
