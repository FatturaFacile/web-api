// <copyright file="ClosureChecklistTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Closing;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The checks of the closure of a project and their wording.</summary>
public sealed class ClosureChecklistTests
{
    private static readonly ClosureFigures Clean = new(0, 0, BillsTimeAndMaterials: true, 0m, 0, 0, RecognisesRevenue: true, 0m, 0m);

    /// <summary>A project with nothing pending has no blocker and no warning.</summary>
    [Fact]
    public void Clean_HasNothingToReport()
    {
        Assert.Empty(ClosureChecklist.Blockers(Clean));
        Assert.Empty(ClosureChecklist.Warnings(Clean));
    }

    /// <summary>Every pending thing is a blocker, in the order of the checks.</summary>
    [Fact]
    public void Pending_BlocksTheClosure()
    {
        var figures = new ClosureFigures(2, 3, BillsTimeAndMaterials: true, 150m, 4, 5, RecognisesRevenue: true, 70m, 0m);

        var blockers = ClosureChecklist.Blockers(figures);

        Assert.Equal(
            [ClosureChecklist.OpenTimesheets, ClosureChecklist.PendingExpenses, ClosureChecklist.UnbilledTimeAndMaterials, ClosureChecklist.UnbilledMilestones, ClosureChecklist.DraftInvoices, ClosureChecklist.UnbilledRecognisedRevenue],
            blockers.Select(b => b.Code));
        Assert.Equal([2, 3, 0, 4, 5, 0], blockers.Select(b => b.Count));
        Assert.Equal([0m, 0m, 150m, 0m, 0m, 70m], blockers.Select(b => b.Amount));
    }

    /// <summary>Unbilled hours do not block a contract that does not recharge them, nor unbilled revenue a project that does not recognise it.</summary>
    [Fact]
    public void FixedPrice_IgnoresTheQueueAndTheRevenue()
    {
        var figures = new ClosureFigures(0, 0, BillsTimeAndMaterials: false, 150m, 0, 0, RecognisesRevenue: false, 70m, 0m);

        Assert.Empty(ClosureChecklist.Blockers(figures));
    }

    /// <summary>Open commitments are a warning.</summary>
    [Fact]
    public void Commitments_AreOnlyAWarning()
    {
        var figures = Clean with { OpenCommitments = 99m };

        var warning = Assert.Single(ClosureChecklist.Warnings(figures));

        Assert.Equal((ClosureChecklist.OpenCommitments, 99m), (warning.Code, warning.Amount));
        Assert.Empty(ClosureChecklist.Blockers(figures));
    }

    /// <summary>The figures are required.</summary>
    [Fact]
    public void Figures_AreRequired()
    {
        Assert.Throws<ArgumentNullException>(() => ClosureChecklist.Blockers(null!));
        Assert.Throws<ArgumentNullException>(() => ClosureChecklist.Warnings(null!));
    }

    /// <summary>Without translations the English fallback is filled with the count and the amount.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Wording_FillsTheFallback()
    {
        var wording = new ClosureWording(new StubTranslator(null));

        var timesheets = await wording.DescribeAsync(new ClosureIssue(ClosureChecklist.OpenTimesheets, 3, 0m), CancellationToken.None);
        var unbilled = await wording.DescribeAsync(new ClosureIssue(ClosureChecklist.UnbilledTimeAndMaterials, 0, 12.5m), CancellationToken.None);

        Assert.Equal("3 timesheets are still draft, submitted or rejected.", timesheets);
        Assert.Contains("12.50", unbilled, StringComparison.Ordinal);
    }

    /// <summary>A translation is used as it comes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Wording_UsesTheTranslation()
    {
        var translator = new StubTranslator("tradotto");
        var wording = new ClosureWording(translator);

        var text = await wording.DescribeAsync(new ClosureIssue(ClosureChecklist.DraftInvoices, 1, 0m), CancellationToken.None);

        Assert.Equal("tradotto", text);
        Assert.Equal("prj.closing.draft_invoices", translator.Asked.Single());
        await Assert.ThrowsAsync<ArgumentNullException>(() => wording.DescribeAsync(null!, CancellationToken.None));
    }

    private sealed class StubTranslator(string? answer) : ITranslator
    {
        public List<string> Asked { get; } = [];

        public Task<string?> TranslateAsync(string qualifiedKey, LocaleCode? locale = null, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
        {
            Asked.Add(qualifiedKey);
            return Task.FromResult(answer);
        }

        public Task<IReadOnlyDictionary<string, string>> GetBundleAsync(LocaleCode locale, string? group = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>(StringComparer.Ordinal));
    }
}
