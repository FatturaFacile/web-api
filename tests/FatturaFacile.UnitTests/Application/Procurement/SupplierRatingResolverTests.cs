// <copyright file="SupplierRatingResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierRatingResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData("64.555", "64.56")]
    [InlineData("120", "100")]
    [InlineData("-3", "0")]
    [InlineData("0", "0")]
    public async Task ResolveAsync_UsesTheScoreKeptOnTheSupplierClamped(string kept, string expected)
    {
        var supplier = _harness.AddSupplier();
        ProcurementHarness.SetProperty(supplier, nameof(Supplier.RatingScore), (decimal?)decimal.Parse(kept, CultureInfo.InvariantCulture));

        var scores = await ScoresAsync(supplier);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), scores[supplier.Id]);
    }

    [Fact]
    public async Task ResolveAsync_PrefersTheKeptScoreToTheScorecardAndTheEvaluation()
    {
        var supplier = _harness.AddSupplier();
        ProcurementHarness.SetProperty(supplier, nameof(Supplier.RatingScore), (decimal?)42m);
        AddScorecard(supplier, 2026, 1, 100m);
        AddEvaluation(supplier, "2026-03-31", 100m, 100m, 100m);

        Assert.Equal(42m, (await ScoresAsync(supplier))[supplier.Id]);
    }

    [Fact]
    public async Task ResolveAsync_AveragesTheOtifAndTheComplianceOfTheLatestScorecard()
    {
        var supplier = _harness.AddSupplier();
        AddScorecard(supplier, 2025, 4, 100m);
        AddScorecard(supplier, 2026, 1, 60m);
        AddScorecard(supplier, 2026, 3, 20m);
        AddEvaluation(supplier, "2026-03-31", 100m, 100m, 100m);

        var scores = await ScoresAsync(supplier);

        Assert.Equal(60m, scores[supplier.Id]);
    }

    [Fact]
    public async Task ResolveAsync_AveragesTheThreeRatesOfTheLatestEvaluationWithoutAScorecard()
    {
        var supplier = _harness.AddSupplier();
        AddEvaluation(supplier, "2025-12-31", 100m, 100m, 100m);
        AddEvaluation(supplier, "2026-06-30", 90m, 60m, 30m);

        var scores = await ScoresAsync(supplier);

        Assert.Equal(60m, scores[supplier.Id]);
    }

    [Theory]
    [InlineData("A", "95")]
    [InlineData("A+", "95")]
    [InlineData(" a ", "95")]
    [InlineData("B", "82.5")]
    [InlineData("C", "67.5")]
    [InlineData("D", "30")]
    [InlineData("72.456", "72.46")]
    [InlineData("250", "100")]
    [InlineData("-5", "0")]
    [InlineData("excellent", "75")]
    [InlineData("", "75")]
    public async Task ResolveAsync_FallsBackToTheMiddleOfTheBandOfTheRatingGrade(string rating, string expected)
    {
        var supplier = _harness.AddSupplier();
        ProcurementHarness.SetProperty(supplier, nameof(Supplier.Rating), rating);

        var scores = await ScoresAsync(supplier);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), scores[supplier.Id]);
    }

    [Fact]
    public async Task ResolveAsync_ScoresASupplierWithoutAGradeAsTheDefault()
    {
        var supplier = _harness.AddSupplier();
        ProcurementHarness.SetProperty(supplier, nameof(Supplier.Rating), null);

        var scores = await ScoresAsync(supplier);

        Assert.Equal(SupplierRatingResolver.DefaultScore, scores[supplier.Id]);
    }

    [Fact]
    public async Task ResolveAsync_ScoresEachSupplierSeparatelyAndSkipsTheUnknownOnes()
    {
        var known = _harness.AddSupplier("SUP-1");
        var other = _harness.AddSupplier("SUP-2");
        ProcurementHarness.SetProperty(other, nameof(Supplier.Rating), "D");
        var unknown = Guid.NewGuid();

        var scores = await _harness.Service<SupplierRatingResolver>().ResolveAsync([known.Id, other.Id, unknown, known.Id], CancellationToken.None);

        Assert.Equal(2, scores.Count);
        Assert.Equal((82.5m, 30m), (scores[known.Id], scores[other.Id]));
        Assert.False(scores.ContainsKey(unknown));
    }

    [Fact]
    public async Task ResolveAsync_IgnoresTheScorecardsAndEvaluationsOfOtherSuppliers()
    {
        var supplier = _harness.AddSupplier("SUP-1");
        var other = _harness.AddSupplier("SUP-2");
        AddScorecard(other, 2026, 1, 10m);
        AddEvaluation(other, "2026-03-31", 10m, 10m, 10m);

        var scores = await ScoresAsync(supplier);

        Assert.Equal(82.5m, scores[supplier.Id]);
    }

    [Fact]
    public Task ResolveAsync_RejectsAMissingList() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<SupplierRatingResolver>().ResolveAsync(null!, CancellationToken.None));

    private Task<IReadOnlyDictionary<Guid, decimal>> ScoresAsync(Supplier supplier) =>
        _harness.Service<SupplierRatingResolver>().ResolveAsync([supplier.Id], CancellationToken.None);

    private void AddScorecard(Supplier supplier, int year, int quarter, decimal otif)
    {
        var card = new SupplierScorecard(supplier.Id, year, quarter);
        card.Record(otif, isAvlActive: true, SupplierScorecard.EmptyData);
        _harness.Repository<SupplierScorecard>().Items.Add(card);
    }

    private void AddEvaluation(Supplier supplier, string periodEnd, decimal onTime, decimal quality, decimal price)
    {
        var end = DateOnly.ParseExact(periodEnd, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var evaluation = new SupplierEvaluation(supplier.Id, Guid.NewGuid(), end.AddMonths(-3), end);
        evaluation.Conclude(onTime, quality, price, SupplierRatings.A, isApprovedVendor: true, null);
        _harness.Repository<SupplierEvaluation>().Items.Add(evaluation);
    }
}
