// <copyright file="QuotingHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;
using IPasswordHasher = FatturaFacile.Application.Common.Interfaces.IPasswordHasher;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The in-memory repositories and the services of the quoting module, on top of the pricing harness (policies, products and
/// margin documents).
/// </summary>
public sealed class QuotingHarness
{
    public static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    public QuotingHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        Tenants.SetupGet(t => t.TenantId).Returns(PricingEngineHarness.Tenant);
        User.SetupGet(u => u.UserId).Returns(UserId);
        Hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns<string>(pin => "hash:" + pin);
        Audit = new QuoteAuditTrail(Events, Clock.Object);
        Writer = new QuoteDraftWriter(Quotes, Sections, Lines, Tenants.Object, Clock.Object, Options);
    }

    public Guid UserId { get; } = Guid.NewGuid();

    public PricingEngineHarness Pricing { get; } = new();

    public InMemoryRepository<CpqQuote> Quotes => Pricing.CpqQuotes;

    public InMemoryRepository<CpqQuoteLine> Lines => Pricing.CpqQuoteLines;

    public InMemoryRepository<CpqQuoteSection> Sections { get; } = new();

    public InMemoryRepository<CpqAuditEvent> Events { get; } = new();

    public InMemoryRepository<CpqSignatureEnvelope> Envelopes { get; } = new();

    public InMemoryRepository<CpqComment> Comments { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IPasswordHasher> Hasher { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public IOptions<QuotingOptions> Options { get; } = Microsoft.Extensions.Options.Options.Create(new QuotingOptions { PortalUrl = "https://portal.test/proposals/", DefaultValidityDays = 30 });

    public QuoteAuditTrail Audit { get; }

    public QuoteDraftWriter Writer { get; }

    public CpqQuote AddQuote(string customer = "Acme", decimal? minMargin = null, int sequence = 1)
    {
        var quote = new CpqQuote("OFF-2026-" + sequence.ToString("00000", System.Globalization.CultureInfo.InvariantCulture) + ".01", "OFF", 2026, sequence);
        quote.AssignTenant(PricingEngineHarness.Tenant);
        quote.StartChain();
        quote.SetHeader(new CpqQuoteHeader { CustomerName = customer, MinMarginPercent = minMargin });
        Quotes.Items.Add(quote);
        return quote;
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder with optional parameters.")]
    public CpqQuoteLine AddLine(CpqQuote quote, string description, decimal quantity = 1m, decimal price = 0m, decimal cost = 0m, decimal tax = 0m, Guid? productId = null, int order = 0)
    {
        var line = new CpqQuoteLine(quote.Id, CpqLineTypes.Product, description);
        line.AssignTenant(quote.TenantId);
        line.SetValues(new CpqQuoteLineValues { Quantity = quantity, UnitPrice = price, UnitCost = cost, TaxRate = tax, ProductId = productId });
        line.Place(null, order);
        Lines.Items.Add(line);
        return line;
    }

    public CpqQuoteSection AddSection(CpqQuote quote, string title, int order = 0)
    {
        var section = new CpqQuoteSection(quote.Id, title);
        section.AssignTenant(quote.TenantId);
        section.MoveTo(order);
        Sections.Items.Add(section);
        return section;
    }
}
