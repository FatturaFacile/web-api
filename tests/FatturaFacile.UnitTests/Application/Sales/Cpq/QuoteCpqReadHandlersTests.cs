// <copyright file="QuoteCpqReadHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteCpqReadHandlersTests
{
    private readonly CpqHarness _cpq = new();

    private GetQuoteMarginQueryHandler Margin => new(_cpq.Sales.Quotes, _cpq.Sales.Lines, _cpq.Sales.Visibility);

    private SimulateQuoteMarginQueryHandler Simulator => new(_cpq.Sales.Quotes, _cpq.Sales.Lines, _cpq.Sales.Visibility);

    private ListQuoteRevisionsQueryHandler Revisions => new(_cpq.Sales.Quotes);

    private GetQuoteRevisionDiffQueryHandler Differ => new(_cpq.Sales.Quotes, _cpq.Sales.Lines, _cpq.Sales.Visibility);

    private PreviewQuotePdfQueryHandler Previewer => new(_cpq.Sales.Quotes, _cpq.Sales.Lines, _cpq.Renderer);

    [Fact]
    public async Task Margin_ComputesTheFiguresOfTheLinesTheCustomerPaysFor()
    {
        _cpq.Sales.GrantRole(TenantRoles.Accountant);
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 10m, cost: 40m, position: 0);
        _ = _cpq.AddLine(quote, unitPrice: 50m, cost: 10m, optional: true, selected: false, position: 1);

        var result = await Margin.Handle(new GetQuoteMarginQuery(quote.Id), CancellationToken.None);

        Assert.Single(result.Lines);
        Assert.Equal((90m, 40m, 50m), (result.Totals.NetTotal, result.Totals.CostTotal, result.Totals.MarginAmount));
        Assert.Equal(55.56m, result.Totals.MarginPercent);
    }

    [Fact]
    public async Task Margin_RefusesUnknownQuotesCallersWithoutCostVisibilityAndNullRequests()
    {
        var quote = _cpq.Sales.AddQuote();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Margin.Handle(new GetQuoteMarginQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Margin.Handle(new GetQuoteMarginQuery(quote.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Margin.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Simulate_ReturnsTheCurrentAndTheSimulatedFiguresWithoutStoringAnything()
    {
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, cost: 50m);

        var result = await Simulator.Handle(new SimulateQuoteMarginQuery(quote.Id, QuoteSimulationModes.DiscountPercent, 10m, null, null, null), CancellationToken.None);

        Assert.Equal(100m, result.Current.NetTotal);
        Assert.Equal(90m, result.Simulated.NetTotal);
        Assert.Equal(10m, result.GlobalDiscountPercent);
        Assert.True(result.Achievable);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Simulate_AppliesTheSurchargeTheSetupCostAndTheExchangeRate()
    {
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, cost: 10m);

        var result = await Simulator.Handle(new SimulateQuoteMarginQuery(quote.Id, QuoteSimulationModes.DiscountPercent, 0m, 20m, 5m, 2m), CancellationToken.None);

        Assert.Equal(120m, result.Current.NetTotal);
        Assert.Equal(25m, result.Current.CostTotal);
        Assert.Equal(20m, result.Current.SurchargeAmount);
    }

    [Fact]
    public async Task Simulate_RefusesUnknownQuotesAndCallersWithoutCostVisibility()
    {
        var quote = _cpq.Sales.AddQuote();
        var query = new SimulateQuoteMarginQuery(quote.Id, QuoteSimulationModes.DiscountPercent, 1m, null, null, null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Simulator.Handle(query with { QuoteId = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Simulator.Handle(query, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Simulator.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Revisions_ListsTheWholeGroupOldestFirstFromAnyRevision()
    {
        var first = _cpq.Sales.AddQuote("QT-1");
        first.SetRevisionNotes("first");
        var second = first.CreateRevision("QT-2", SalesFixtures.Today);
        second.AssignTenant(_cpq.Sales.TenantId);
        var third = second.CreateRevision("QT-3", SalesFixtures.Today);
        third.AssignTenant(_cpq.Sales.TenantId);
        _cpq.Sales.Quotes.Items.Add(third);
        _cpq.Sales.Quotes.Items.Add(second);
        _ = _cpq.Sales.AddQuote("QT-OTHER");

        var fromFirst = await Revisions.Handle(new ListQuoteRevisionsQuery(first.Id), CancellationToken.None);
        var fromThird = await Revisions.Handle(new ListQuoteRevisionsQuery(third.Id), CancellationToken.None);

        Assert.Equal(["QT-1", "QT-2", "QT-3"], fromFirst.Select(r => r.QuoteNumber));
        Assert.Equal(fromFirst.Select(r => r.Id), fromThird.Select(r => r.Id));
        Assert.Equal([1, 2, 3], fromFirst.Select(r => r.RevisionNumber));
        Assert.Equal("first", fromFirst[0].RevisionNotes);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Revisions.Handle(new ListQuoteRevisionsQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Revisions.Handle(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDto.From(null!));
    }

    [Fact]
    public async Task Revisions_OfAQuoteWithoutAGroupListsJustItself()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-9", SalesFixtures.Today, "EUR");
        quote.AssignTenant(_cpq.Sales.TenantId);
        _cpq.Sales.Quotes.Items.Add(quote);

        var result = await Revisions.Handle(new ListQuoteRevisionsQuery(quote.Id), CancellationToken.None);

        Assert.Equal(quote.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task Diff_ComparesTwoRevisionsOfTheSameQuote()
    {
        _cpq.Sales.GrantRole(TenantRoles.Admin);
        var first = _cpq.Sales.AddQuote("QT-1");
        _ = _cpq.AddLine(first, unitPrice: 100m, cost: 40m);
        var second = first.CreateRevision("QT-2", SalesFixtures.Today);
        second.AssignTenant(_cpq.Sales.TenantId);
        _cpq.Sales.Quotes.Items.Add(second);
        var changed = _cpq.Sales.AddItem(second, "Line 0", 0, 2m, 100m);
        changed.SetCosts(40m, 0m);

        var diff = await Differ.Handle(new GetQuoteRevisionDiffQuery(first.Id, second.Id), CancellationToken.None);

        var line = Assert.Single(diff.Items.Modified);
        Assert.True(line.Changes.ContainsKey("quantity"));
        Assert.Equal(first.Id, diff.From.Id);
        Assert.Equal(second.Id, diff.To.Id);
        Assert.True(diff.Totals.ContainsKey("margin_percent"));
    }

    [Fact]
    public async Task Diff_RefusesUnknownQuotesAndQuotesOfDifferentGroups()
    {
        var first = _cpq.Sales.AddQuote("QT-1");
        var other = _cpq.Sales.AddQuote("QT-2");

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Differ.Handle(new GetQuoteRevisionDiffQuery(Guid.NewGuid(), other.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Differ.Handle(new GetQuoteRevisionDiffQuery(first.Id, Guid.NewGuid()), CancellationToken.None));
        var refused = await Assert.ThrowsAsync<RequestValidationException>(() => Differ.Handle(new GetQuoteRevisionDiffQuery(first.Id, other.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Differ.Handle(null!, CancellationToken.None));

        Assert.True(refused.Errors.ContainsKey("quote"));
    }

    [Fact]
    public async Task Preview_RendersThePdfInTheChosenLanguageWithoutACertificate()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m);

        var file = await Previewer.Handle(new PreviewQuotePdfQuery(quote.Id, "en", ShowTechnicalDetails: false), CancellationToken.None);

        Assert.True(file.Content.Length > 0);
        Assert.EndsWith(".pdf", file.FileName, StringComparison.Ordinal);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Previewer.Handle(new PreviewQuotePdfQuery(Guid.NewGuid(), "en"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Previewer.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task CostVisibility_RefusesRolesThatDoNotSeeCosts()
    {
        _cpq.Sales.GrantRole(TenantRoles.Member);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _cpq.Sales.Visibility.EnsureCanViewCostAsync(CancellationToken.None));
        _cpq.Sales.Memberships.Items.Clear();
        _cpq.Sales.GrantRole("sales_manager");
        await _cpq.Sales.Visibility.EnsureCanViewCostAsync(CancellationToken.None);
    }
}
