// <copyright file="CpqQuoteDraftHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class CpqQuoteDraftHandlersTests
{
    private readonly QuotingHarness _harness = new();

    [Fact]
    public async Task Create_NumbersTheQuote_WritesTheStructure_AndPricesIt()
    {
        var created = await Save(Draft());

        Assert.Equal(("OFF-2026-00001.01", 1, "draft", "Acme"), (created.QuoteNumber, created.Revision, created.Status, created.CustomerName));
        Assert.Equal(created.Id, created.RootQuoteId);
        Assert.Null(created.ParentQuoteId);
        Assert.Equal(("180.00", "39.60", "219.60", "120.00", "33.33"), (created.Totals.Net, created.Totals.Tax, created.Totals.Gross, created.Totals.Cost, created.Totals.MarginPercent));
        var section = Assert.Single(created.Sections!);
        Assert.Equal(("Hardware", "10.0000", 0), (section.Title, section.DiscountPercent, section.SortOrder));
        Assert.Equal(["Server", "Service"], created.Lines!.Select(l => l.Description));
        Assert.Equal(section.Id, created.Lines![0].SectionId);
        Assert.Null(created.Lines[1].SectionId);
        Assert.Equal(("2.0000", "100.0000", "22.0000"), (created.Lines[0].Quantity, created.Lines[0].UnitPrice, created.Lines[0].TaxRate));
        Assert.Equal(PricingEngineHarness.Tenant, _harness.Quotes.Added.Single().TenantId);
        Assert.Null(created.AuditEvents);
        Assert.Equal(2, _harness.Lines.Added.Count);
    }

    [Fact]
    public async Task Create_NumbersTheNextQuoteOfTheYear()
    {
        _ = await Save(Draft());

        var second = await Save(Draft());

        Assert.Equal("OFF-2026-00002.01", second.QuoteNumber);
    }

    [Fact]
    public async Task Create_WithoutStructure_IsAnEmptyDraftWithTheDefaults()
    {
        var created = await Save(new SaveCpqQuoteCommand { CustomerName = new Optional<string?>("Solo") });

        Assert.Empty(created.Lines!);
        Assert.Empty(created.Sections!);
        Assert.Equal(("IT", "it-IT", "EUR", "ses_otp", "0.00"), (created.Jurisdiction, created.Locale, created.Currency, created.SignatureLevel, created.Totals.Net));
        Assert.Null(created.Totals.MarginPercent);
        Assert.False(created.RequiresApproval);
    }

    [Fact]
    public async Task Create_FlagsAMarginBelowTheMinimum()
    {
        var created = await Save(Draft() with { MinMarginPercent = new Optional<decimal?>(50m) });

        Assert.True(created.RequiresApproval);
        Assert.Equal("50.0000", created.MinMarginPercent);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSentFields_AndKeepsTheLineage()
    {
        var created = await Save(Draft());
        var firstLine = created.Lines![0].Id;

        var updated = await Save(new SaveCpqQuoteCommand(created.Id)
        {
            CustomerEmail = new Optional<string?>("info@acme.test"),
            PaymentTerms = new Optional<string?>("30 days"),
            Lines = new Optional<IReadOnlyList<CpqLineInput>?>([Line("Server v2", 1m, 100m, 60m, 22m, id: firstLine)]),
        });

        Assert.Equal((created.Id, "Acme", "info@acme.test", "30 days"), (updated.Id, updated.CustomerName, updated.CustomerEmail, updated.PaymentTerms));
        Assert.Equal(["Server v2"], updated.Lines!.Select(l => l.Description));
        Assert.Equal("100.00", updated.Totals.Net);
        var line = _harness.Lines.Added.TakeLast(1).Single();
        Assert.Equal(firstLine, line.OriginId);
        Assert.DoesNotContain(_harness.Lines.Items, l => string.Equals(l.Description, "Server", StringComparison.Ordinal));
        Assert.Single(_harness.Quotes.Updated);
    }

    [Fact]
    public async Task Update_WithoutStructure_KeepsTheRowsAndRecalculates()
    {
        var created = await Save(Draft());

        var updated = await Save(new SaveCpqQuoteCommand(created.Id) { HeaderDiscountPercent = new Optional<decimal?>(10m) });

        Assert.Equal(("162.00", "10.0000"), (updated.Totals.Net, updated.HeaderDiscountPercent));
        Assert.Equal(2, updated.Lines!.Count);
        Assert.Single(updated.Sections!);
    }

    [Fact]
    public async Task Update_OfAFrozenRevision_Answers422_AndOfAnUnknownOne404()
    {
        var quote = _harness.AddQuote();
        quote.Issue("{}", new string('a', 64), new DateOnly(2026, 7, 1), new string('b', 64), pinHash: null, QuotingHarness.Now.AddDays(5), QuotingHarness.Now);
        var handler = new SaveCpqQuoteCommandHandler(_harness.Quotes, _harness.Writer, _harness.UnitOfWork.Object);

        var frozen = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new SaveCpqQuoteCommand(quote.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveCpqQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Equal(CpqQuote.ImmutableCode, frozen.Code);
    }

    [Fact]
    public async Task Reorder_MovesSectionsAndLines_AcrossSections()
    {
        var quote = _harness.AddQuote();
        var first = _harness.AddSection(quote, "First", order: 0);
        var second = _harness.AddSection(quote, "Second", order: 1);
        var a = _harness.AddLine(quote, "A", price: 10m, order: 0);
        var b = _harness.AddLine(quote, "B", price: 20m, order: 1);
        var handler = new ReorderCpqQuoteCommandHandler(_harness.Quotes, _harness.Writer, _harness.UnitOfWork.Object);

        var result = await handler.Handle(
            new ReorderCpqQuoteCommand(quote.Id)
            {
                SectionOrder = new Optional<IReadOnlyList<string>?>([second.Id.ToString(), first.Id.ToString(), Guid.NewGuid().ToString()]),
                LineOrder = new Optional<IReadOnlyList<CpqLineOrderInput>?>([Order(b.Id, second.Id), Order(a.Id, null), Order(Guid.NewGuid(), null)]),
            },
            CancellationToken.None);

        Assert.Equal(["Second", "First"], result.Sections!.Select(s => s.Title));
        Assert.Equal(["B", "A"], result.Lines!.Select(l => l.Description));
        Assert.Equal(second.Id, result.Lines![0].SectionId);
        Assert.Null(result.Lines[1].SectionId);
        Assert.Equal("30.00", result.Totals.Net);
    }

    [Fact]
    public async Task Reorder_OfAFrozenOrUnknownQuote_IsRefused()
    {
        var quote = _harness.AddQuote();
        quote.Issue("{}", new string('a', 64), new DateOnly(2026, 7, 1), new string('b', 64), pinHash: null, QuotingHarness.Now.AddDays(5), QuotingHarness.Now);
        var handler = new ReorderCpqQuoteCommandHandler(_harness.Quotes, _harness.Writer, _harness.UnitOfWork.Object);
        var empty = new ReorderCpqQuoteCommand(quote.Id) { SectionOrder = new Optional<IReadOnlyList<string>?>([]), LineOrder = new Optional<IReadOnlyList<CpqLineOrderInput>?>([]) };

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(empty, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(empty with { Id = Guid.NewGuid() }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Writer_RefusesMissingArguments()
    {
        var quote = _harness.AddQuote();

        Assert.Throws<ArgumentNullException>(() => QuoteDraftWriter.Recalculate(null!, [], []));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Writer.CreateAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Writer.UpdateAsync(null!, new SaveCpqQuoteCommand(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Writer.UpdateAsync(quote, null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Writer.ReorderAsync(null!, [], [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Writer.ReorderAsync(quote, null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Writer.ReorderAsync(quote, [], null!, CancellationToken.None));
    }

    private static CpqLineOrderInput Order(Guid id, Guid? sectionId) => new() { Id = new Optional<Guid?>(id), SectionId = new Optional<Guid?>(sectionId) };

    private static CpqLineInput Line(string description, decimal quantity, decimal price, decimal cost, decimal tax, string? section = null, Guid? id = null) =>
        new()
        {
            Id = new Optional<Guid?>(id),
            SectionKey = new Optional<string?>(section),
            LineType = new Optional<string?>(CpqLineTypes.Product),
            Description = new Optional<string?>(description),
            Quantity = new Optional<decimal?>(quantity),
            UnitPrice = new Optional<decimal?>(price),
            UnitCost = new Optional<decimal?>(cost),
            TaxRate = new Optional<decimal?>(tax),
        };

    private static SaveCpqQuoteCommand Draft() =>
        new()
        {
            CustomerName = new Optional<string?>("Acme"),
            Sections = new Optional<IReadOnlyList<CpqSectionInput>?>([new CpqSectionInput { Key = new Optional<string?>("hw"), Title = new Optional<string?>("Hardware"), DiscountPercent = new Optional<decimal?>(10m) }]),
            Lines = new Optional<IReadOnlyList<CpqLineInput>?>([Line("Server", 2m, 100m, 60m, 22m, section: "hw"), Line("Service", 0m, 0m, 0m, 0m)]),
        };

    private Task<CpqQuoteDto> Save(SaveCpqQuoteCommand command) =>
        new SaveCpqQuoteCommandHandler(_harness.Quotes, _harness.Writer, _harness.UnitOfWork.Object).Handle(command, CancellationToken.None);
}
