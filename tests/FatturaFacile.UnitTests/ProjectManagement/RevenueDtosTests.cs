// <copyright file="RevenueDtosTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Reports;
using FatturaFacile.Application.ProjectManagement.Wip;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The vocabulary and the small value objects of the revenue and valuation routes.</summary>
public sealed class RevenueDtosTests
{
    /// <summary>The models that draw on a retainer are the retainer one and the hybrid one.</summary>
    /// <param name="model">The model.</param>
    /// <param name="expected">The expected.</param>
    [Theory]
    [InlineData("prepaid_retainer", true)]
    [InlineData("hybrid", true)]
    [InlineData("time_and_materials", false)]
    [InlineData("sal_progress", false)]
    public void UsesRetainer_FollowsTheModel(string model, bool expected) => Assert.Equal(expected, PrjBillingVocabulary.UsesRetainer(model));

    /// <summary>The valuation methods are the three of the engine.</summary>
    [Fact]
    public void WipMethods_AreTheThreeOfTheEngine() =>
        Assert.Equal([PrjBillingVocabulary.WipCostToCost, PrjBillingVocabulary.WipCompletedContract, PrjBillingVocabulary.WipMilestoneProgress], PrjBillingVocabulary.WipMethods);

    /// <summary>The nested figures of the reports start empty.</summary>
    [Fact]
    public void Reports_StartEmpty()
    {
        var profitability = new ProjectProfitabilityDto();

        Assert.Equal(0m, profitability.Cost.Actual);
        Assert.Empty(profitability.Cost.ByCategory);
        Assert.Null(profitability.Margin.GrossMarginPercentage);
        Assert.Null(profitability.Hours.BillableRatioPercentage);
        Assert.Null(profitability.Budget.Status);
        Assert.False(profitability.Forecast.IsLossForecast);
        Assert.Equal(0m, profitability.Revenue.Billed);
        Assert.Empty(new ProjectForecastDto.InflowFigures().Milestones);
        Assert.Equal(0m, new ProjectForecastDto.OutflowFigures().OpenCommitments);
    }

    /// <summary>A run of a valuation carries the flag of its replay.</summary>
    [Fact]
    public void WipOutcome_IsAFlatRun()
    {
        var outcome = new WipRunOutcomeDto { Id = Guid.NewGuid(), Replayed = true };

        Assert.True(outcome.Replayed);
        Assert.NotEqual(Guid.Empty, outcome.Id);
        Assert.Empty(new WipResultDto().Runs);
        Assert.Empty(new WipResultDto().Skipped);
        Assert.Equal(string.Empty, new WipSkippedDto().Reason);
    }

    /// <summary>The words of an invoice of a project without contract follow the currency: euros are Italian, francs follow the request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Wording_FollowsTheCurrencyOfAProjectWithoutContract()
    {
        var translator = new RecordingTranslator();
        var wording = new BillingWording(translator);

        _ = await wording.TimeAndMaterialsNotesAsync("EUR", "P-1", new DateOnly(2026, 3, 31), CancellationToken.None);
        var staff = await wording.StaffAsync("CHF", CancellationToken.None);

        Assert.Equal(["it-IT", null], translator.Locales);
        Assert.Equal("staff", staff);
    }

    private sealed class RecordingTranslator : FatturaFacile.Application.Abstractions.ITranslator
    {
        public List<string?> Locales { get; } = [];

        public Task<string?> TranslateAsync(string qualifiedKey, FatturaFacile.Domain.ValueObjects.LocaleCode? locale = null, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
        {
            Locales.Add(locale?.Value);
            return Task.FromResult<string?>(null);
        }

        public Task<IReadOnlyDictionary<string, string>> GetBundleAsync(FatturaFacile.Domain.ValueObjects.LocaleCode locale, string? group = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>(StringComparer.Ordinal));
    }
}
