// <copyright file="QuoteServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class QuoteServicesTests
{
    private readonly SalesHarness _sales = new();

    [Fact]
    public async Task WriteAsync_StoresTheLinesInOrderWithTheTenantAndComputesTheTotals()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-1", SalesFixtures.Today, "EUR");
        var product = Guid.NewGuid();
        QuoteLineInput[] inputs =
        [
            SalesFixtures.Line(quantity: 2m, unitPrice: 50m, taxRate: 22m, discount: 10m, description: "First", cost: 30m, labor: 5m, product: product, snapshot: /*lang=json,strict*/ """{"cost":1}"""),
            SalesFixtures.Line(quantity: 1m, unitPrice: 33.33m, taxRate: 22m, description: "Second"),
        ];

        var totals = await _sales.Lines.WriteAsync(quote, inputs, replace: false, CancellationToken.None);

        Assert.Equal(123.33m, totals.TotalNet);
        Assert.Equal(27.13m, totals.TotalTax);
        Assert.Equal(150.46m, totals.TotalGross);
        Assert.Equal((133.33m, 10m, 123.33m, 27.13m, 150.46m), (quote.Subtotal, quote.DiscountAmount, quote.TotalNet, quote.TotalTax, quote.TotalGross));
        var rows = _sales.Items.Added;
        Assert.Equal(["First", "Second"], rows.Select(r => r.Description));
        Assert.Equal([0, 1], rows.Select(r => r.Position));
        Assert.All(rows, r => Assert.Equal(_sales.TenantId, r.TenantId));
        Assert.All(rows, r => Assert.Equal(quote.Id, r.QuoteId));
        Assert.Equal((10m, 90m, 30m, 5m, product), (rows[0].DiscountPercentage, rows[0].LineTotal, rows[0].CostPrice, rows[0].LaborCost, rows[0].ProductId));
        Assert.Equal(/*lang=json,strict*/ """{"cost":1}""", rows[0].ConfigurationSnapshot);
        Assert.Equal((0m, 33.33m, 0m, 0m), (rows[1].DiscountPercentage, rows[1].LineTotal, rows[1].CostPrice, rows[1].LaborCost));
        Assert.True(rows[1].IsSelected);
        Assert.False(rows[1].IsOptional);
    }

    [Fact]
    public async Task WriteAsync_LeavesUnselectedOptionalLinesOutOfTheTotals()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-1", SalesFixtures.Today, "EUR");
        QuoteLineInput[] inputs =
        [
            SalesFixtures.Line(unitPrice: 100m, taxRate: 0m),
            SalesFixtures.Line(unitPrice: 40m, taxRate: 0m, optional: true, selected: false),
            SalesFixtures.Line(unitPrice: 10m, taxRate: 0m, optional: true, selected: true),
            SalesFixtures.Line(unitPrice: 1m, taxRate: 0m, optional: false, selected: false),
        ];

        var totals = await _sales.Lines.WriteAsync(quote, inputs, replace: false, CancellationToken.None);

        Assert.Equal(111m, totals.TotalNet);
        Assert.Equal(4, _sales.Items.Added.Count);
        Assert.Equal(40m, _sales.Items.Added[1].LineTotal);
        Assert.False(_sales.Items.Added[1].IsSelected);
    }

    [Fact]
    public async Task WriteAsync_UsesTheTenantOfTheQuoteWhenItHasOne()
    {
        var tenant = Guid.NewGuid();
        var quote = new Quote(Guid.NewGuid(), "QT-1", SalesFixtures.Today, "EUR");
        quote.AssignTenant(tenant);

        _ = await _sales.Lines.WriteAsync(quote, [SalesFixtures.Line()], replace: false, CancellationToken.None);

        Assert.Equal(tenant, _sales.Items.Added.Single().TenantId);
    }

    [Fact]
    public async Task WriteAsync_Replace_RemovesTheStoredLinesOfThatQuoteOnly()
    {
        var quote = _sales.AddQuote();
        var other = _sales.AddQuote("QT-2026-0002");
        var stale = _sales.AddItem(quote, "Old");
        var untouched = _sales.AddItem(other, "Other");

        _ = await _sales.Lines.WriteAsync(quote, [SalesFixtures.Line(description: "New")], replace: true, CancellationToken.None);

        Assert.DoesNotContain(stale, _sales.Items.Items);
        Assert.Contains(untouched, _sales.Items.Items);
        Assert.Equal(["New"], _sales.Items.Added.Select(i => i.Description));
    }

    [Fact]
    public async Task WriteAsync_NullArguments_Throw()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-1", SalesFixtures.Today, "EUR");

        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Lines.WriteAsync(null!, [], replace: false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Lines.WriteAsync(quote, null!, replace: false, CancellationToken.None));
    }

    [Fact]
    public async Task ListAsync_ReturnsTheLinesOfTheQuoteByPosition()
    {
        var quote = _sales.AddQuote();
        _ = _sales.AddItem(quote, "Third", position: 2);
        _ = _sales.AddItem(quote, "First", position: 0);
        _ = _sales.AddItem(quote, "Second", position: 1);
        _ = _sales.AddItem(_sales.AddQuote("QT-2026-0002"), "Elsewhere");

        var rows = await _sales.Lines.ListAsync(quote.Id, CancellationToken.None);

        Assert.Equal(["First", "Second", "Third"], rows.Select(r => r.Description));
    }

    [Fact]
    public void ToInput_CopiesAStoredLine()
    {
        var quote = _sales.AddQuote();
        var item = _sales.AddItem(quote, "Line", quantity: 2m, unitPrice: 10m, taxRate: 8m);
        item.SetCosts(3m, 1m);
        item.SetOptional(isOptional: true, isSelected: false);
        item.SetConfigurationSnapshot(/*lang=json,strict*/ """{"a":1}""");
        item.SetProduct(Guid.NewGuid());

        var input = QuoteLineStore.ToInput(item);

        Assert.Equal((item.ProductId, "Line", 2m, 10m, 8m, 0m, 3m, 1m, true, false), (input.ProductId, input.Description, input.Quantity, input.UnitPrice, input.TaxRate, input.DiscountPercentage, input.CostPrice, input.LaborCost, input.IsOptional, input.IsSelected));
        Assert.Equal(1, input.ConfigurationSnapshot!.Value.GetProperty("a").GetInt32());
        Assert.Throws<ArgumentNullException>(() => QuoteLineStore.ToInput(null!));
    }

    [Theory]
    [InlineData(TenantRoles.Owner, true)]
    [InlineData(TenantRoles.Admin, true)]
    [InlineData("sales_manager", true)]
    [InlineData(TenantRoles.Accountant, true)]
    [InlineData(TenantRoles.Member, false)]
    [InlineData(TenantRoles.AccountantReadonly, false)]
    public async Task CostVisibility_DependsOnTheRoleInTheActiveTenant(string role, bool expected)
    {
        _sales.GrantRole(role);

        Assert.Equal(expected, await _sales.Visibility.CanViewCostAsync(CancellationToken.None));
    }

    [Fact]
    public async Task CostVisibility_WithoutMembershipUserOrTenant_IsFalse()
    {
        var withoutMembership = await _sales.Visibility.CanViewCostAsync(CancellationToken.None);
        _sales.GrantRole(TenantRoles.Owner);
        _sales.User.SetupGet(u => u.UserId).Returns((Guid?)null);
        var withoutUser = await _sales.Visibility.CanViewCostAsync(CancellationToken.None);
        _sales.User.SetupGet(u => u.UserId).Returns(_sales.UserId);
        _sales.Tenants.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var withoutTenant = await _sales.Visibility.CanViewCostAsync(CancellationToken.None);
        _sales.Tenants.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        var otherTenant = await _sales.Visibility.CanViewCostAsync(CancellationToken.None);

        Assert.False(withoutMembership);
        Assert.False(withoutUser);
        Assert.False(withoutTenant);
        Assert.False(otherTenant);
    }

    [Fact]
    public async Task Assembler_ShowsCostsToACostVisibleRole()
    {
        _sales.GrantRole(TenantRoles.Owner);
        var contact = _sales.AddContact("Acme");
        var quote = _sales.AddQuote(contact: contact.Id);
        var item = _sales.AddItem(quote);
        item.SetCosts(40m, 10m);
        item.SetConfigurationSnapshot(/*lang=json,strict*/ """{"cost":5,"color":"red"}""");

        var dto = await _sales.Assembler.AssembleAsync(quote, CancellationToken.None);

        var line = Assert.Single(dto.Items!);
        Assert.Equal((40m, 10m), (line.CostPrice, line.LaborCost));
        Assert.NotNull(line.MarginPercentage);
        Assert.True(line.ConfigurationSnapshot!.Value.TryGetProperty("cost", out _));
        Assert.Equal(new QuoteContactDto(contact.Id, "Acme"), dto.Contact);
        Assert.Equal(quote.QuoteNumber, dto.QuoteNumber);
    }

    [Fact]
    public async Task Assembler_HidesCostsAndMarginFromOtherRoles()
    {
        _sales.GrantRole(TenantRoles.Member);
        var quote = _sales.AddQuote();
        var item = _sales.AddItem(quote);
        item.SetCosts(40m, 10m);
        item.SetConfigurationSnapshot(/*lang=json,strict*/ """{"cost":5,"margin":2,"color":"red"}""");

        var dto = await _sales.Assembler.AssembleAsync(quote, CancellationToken.None);

        var line = Assert.Single(dto.Items!);
        Assert.Null(line.CostPrice);
        Assert.Null(line.LaborCost);
        Assert.Null(line.MarginPercentage);
        Assert.False(line.ConfigurationSnapshot!.Value.TryGetProperty("cost", out _));
        Assert.Equal("red", line.ConfigurationSnapshot.Value.GetProperty("color").GetString());
        Assert.Null(dto.Contact);
    }

    [Fact]
    public async Task Assembler_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => _sales.Assembler.Assemble(null!, [], null, showCost: true));
        Assert.Throws<ArgumentNullException>(() => _sales.Assembler.Assemble(SalesFixtures.Quote(), null!, null, showCost: true));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Assembler.AssembleAsync(null!, CancellationToken.None));
        Assert.Null(QuoteAssembler.Summarize(null));
    }

    [Fact]
    public void Rules_AssertEditable_RefusesAcceptedAndInvoicedQuotes()
    {
        QuoteLifecycleRules.AssertEditable(SalesFixtures.Quote(status: QuoteStatus.Sent));

        Assert.Throws<ForbiddenAccessException>(() => QuoteLifecycleRules.AssertEditable(SalesFixtures.Quote(status: QuoteStatus.Accepted)));
        Assert.Throws<ArgumentNullException>(() => QuoteLifecycleRules.AssertEditable(null!));
    }

    [Fact]
    public void Rules_AssertTransition_ReportsTheStatusField()
    {
        QuoteLifecycleRules.AssertTransition(QuoteStatus.Draft, QuoteStatus.Sent);
        QuoteLifecycleRules.AssertTransition(QuoteStatus.Sent, QuoteStatus.Sent);

        var error = Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertTransition(QuoteStatus.Accepted, QuoteStatus.Draft));

        Assert.Equal("A document in status accepted cannot move to draft.", error.Errors["status"].Single());
    }

    [Fact]
    public void Rules_AssertLinesReplaceable_RefusesAClosedQuote()
    {
        QuoteLifecycleRules.AssertLinesReplaceable(SalesFixtures.Quote(status: QuoteStatus.Approved));

        var error = Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertLinesReplaceable(SalesFixtures.Quote(status: QuoteStatus.Accepted)));

        Assert.True(error.Errors.ContainsKey("items"));
        Assert.Throws<ArgumentNullException>(() => QuoteLifecycleRules.AssertLinesReplaceable(null!));
    }

    [Fact]
    public void Rules_AssertRevisable_RefusesAClosedQuote()
    {
        QuoteLifecycleRules.AssertRevisable(SalesFixtures.Quote(status: QuoteStatus.Sent));

        var error = Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertRevisable(SalesFixtures.Quote(status: QuoteStatus.Superseded)));

        Assert.True(error.Errors.ContainsKey("status"));
        Assert.Throws<ArgumentNullException>(() => QuoteLifecycleRules.AssertRevisable(null!));
    }

    [Theory]
    [InlineData(QuoteStatus.Draft, true)]
    [InlineData(QuoteStatus.Approved, true)]
    [InlineData(QuoteStatus.Sent, true)]
    [InlineData(QuoteStatus.Accepted, true)]
    [InlineData(QuoteStatus.PendingApproval, false)]
    [InlineData(QuoteStatus.Rejected, false)]
    [InlineData(QuoteStatus.Expired, false)]
    [InlineData(QuoteStatus.Superseded, false)]
    public void Rules_AssertConvertible_NeedsAStatusThatCanBecomeAccepted(string status, bool convertible)
    {
        var quote = SalesFixtures.Quote(status: status);

        if (convertible)
        {
            QuoteLifecycleRules.AssertConvertible(quote);
        }
        else
        {
            var error = Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertConvertible(quote));
            Assert.True(error.Errors.ContainsKey("quote"));
        }

        Assert.Throws<ArgumentNullException>(() => QuoteLifecycleRules.AssertConvertible(null!));
    }

    [Fact]
    public void Rules_AssertSignable_RefusesSignedAndClosedQuotes()
    {
        var signed = SalesFixtures.Quote();
        signed.Sign("Jane", "data", SalesFixtures.Now);

        QuoteLifecycleRules.AssertSignable(SalesFixtures.Quote(status: QuoteStatus.Sent));
        var alreadySigned = Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertSignable(signed));
        var closed = Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertSignable(SalesFixtures.Quote(status: QuoteStatus.Rejected)));

        Assert.Equal("This quote has already been signed.", alreadySigned.Errors["quote"].Single());
        Assert.Equal("A rejected or expired quote cannot be signed.", closed.Errors["quote"].Single());
        Assert.Throws<ArgumentNullException>(() => QuoteLifecycleRules.AssertSignable(null!));
    }

    [Fact]
    public async Task Rules_AssertWithinValidity_RefusesAnOpenQuotePastItsDate()
    {
        var today = SalesFixtures.Today;
        var expired = SalesFixtures.Quote(status: QuoteStatus.Sent, validUntil: today.AddDays(-1));
        var lastDay = SalesFixtures.Quote(status: QuoteStatus.Sent, validUntil: today);
        var unlimited = SalesFixtures.Quote(status: QuoteStatus.Sent);
        var accepted = SalesFixtures.Quote(status: QuoteStatus.Accepted, validUntil: today.AddDays(-30));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.Rules.AssertWithinValidityAsync(expired, CancellationToken.None));
        await _sales.Rules.AssertWithinValidityAsync(lastDay, CancellationToken.None);
        await _sales.Rules.AssertWithinValidityAsync(unlimited, CancellationToken.None);
        await _sales.Rules.AssertWithinValidityAsync(accepted, CancellationToken.None);

        Assert.True(error.Errors.ContainsKey("quote"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Rules.AssertWithinValidityAsync(null!, CancellationToken.None));
    }
}
