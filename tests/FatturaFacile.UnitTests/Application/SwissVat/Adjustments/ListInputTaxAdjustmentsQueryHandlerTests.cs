// <copyright file="ListInputTaxAdjustmentsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Adjustments;

public sealed class ListInputTaxAdjustmentsQueryHandlerTests
{
    private readonly InMemoryRepository<SwissVatInputTaxAdjustment> _adjustments = new();

    [Fact]
    public async Task Handle_ListsNewestFirst()
    {
        _adjustments.Items.Add(Adjustment("old", new DateOnly(2025, 1, 1)));
        _adjustments.Items.Add(Adjustment("new", new DateOnly(2026, 6, 1)));

        var rows = await Handler().Handle(new ListInputTaxAdjustmentsQuery(), CancellationToken.None);

        Assert.Equal(["new", "old"], rows.Select(r => r.Description));
    }

    [Fact]
    public async Task Handle_FiltersByYearAndStatus()
    {
        _adjustments.Items.Add(Adjustment("a", new DateOnly(2025, 1, 1)));
        var approved = Adjustment("b", new DateOnly(2026, 1, 1));
        approved.Approve(null);
        _adjustments.Items.Add(approved);
        _adjustments.Items.Add(Adjustment("c", new DateOnly(2026, 2, 1)));

        var byYear = await Handler().Handle(new ListInputTaxAdjustmentsQuery(Year: 2026), CancellationToken.None);
        var byStatus = await Handler().Handle(new ListInputTaxAdjustmentsQuery(Status: "approved"), CancellationToken.None);
        var both = await Handler().Handle(new ListInputTaxAdjustmentsQuery(2025, "approved"), CancellationToken.None);

        Assert.Equal(["c", "b"], byYear.Select(r => r.Description));
        Assert.Equal(["b"], byStatus.Select(r => r.Description));
        Assert.Empty(both);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static SwissVatInputTaxAdjustment Adjustment(string description, DateOnly date) =>
        new(new InputTaxAdjustmentValues("autoconsumo", date, null, description, null, null, null, null, null, 10m, null));

    private ListInputTaxAdjustmentsQueryHandler Handler() => new(_adjustments);
}
