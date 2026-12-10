// <copyright file="CpqHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Wires the CPQ services (approval ladder, signature links, PDF) over the in-memory sales harness.
/// </summary>
public sealed class CpqHarness
{
    /// <summary>
    /// The PNG signature used by the tests: the magic bytes followed by two bytes.
    /// </summary>
    public const string PngBase64 = "iVBORw0KGgoAAQ==";

    public CpqHarness()
    {
        Translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        Evaluator = new QuoteApprovalEvaluator(Tiers, Approvals, Sales.Lines);
        Links = new QuoteSignatureLinks(new InMemoryCrossTenantReader<QuoteSignatureRequest>(Signatures), Signatures, Evaluator, Sales.Tenants.Object, Sales.Clock.Object);
        Gate = new QuoteRoleGate(Sales.Memberships, Sales.User.Object, Sales.Tenants.Object);
        Renderer = new QuotePdfRenderer(Translator.Object, Sales.Contacts);
    }

    public SalesHarness Sales { get; } = new();

    public InMemoryRepository<QuoteApprovalTier> Tiers { get; } = new();

    public InMemoryRepository<QuoteApprovalRequest> Approvals { get; } = new();

    public InMemoryRepository<QuoteSignatureRequest> Signatures { get; } = new();

    public Mock<ITranslator> Translator { get; } = new();

    public QuoteApprovalEvaluator Evaluator { get; }

    public QuoteSignatureLinks Links { get; }

    public QuoteRoleGate Gate { get; }

    public QuotePdfRenderer Renderer { get; }

    public QuoteApprovalTier AddTier(int level, string role = "sales_manager", decimal? maxLine = null, decimal? maxGlobal = null, decimal? minMargin = null, bool active = true)
    {
        var tier = new QuoteApprovalTier(level, string.Create(CultureInfo.InvariantCulture, $"Level {level}"), role);
        tier.AssignTenant(Sales.TenantId);
        tier.SetLimits(maxLine, maxGlobal, minMargin);
        tier.SetActive(active);
        Tiers.Items.Add(tier);
        return tier;
    }

#pragma warning disable S107
    public QuoteItem AddLine(Quote quote, decimal quantity = 1m, decimal unitPrice = 100m, decimal discount = 0m, decimal cost = 0m, decimal labor = 0m, bool optional = false, bool selected = true, string? snapshot = null, int position = 0)
    {
        var item = Sales.AddItem(quote, string.Create(CultureInfo.InvariantCulture, $"Line {position}"), position, quantity, unitPrice);
        item.SetAmounts(discount, quantity * unitPrice * (100m - discount) / 100m);
        item.SetCosts(cost, labor);
        item.SetOptional(optional, selected);
        item.SetConfigurationSnapshot(snapshot);
        return item;
    }

#pragma warning restore S107

    public QuoteSignatureRequest AddLink(Quote quote, string token = "tok", string locale = "it", DateTime? expiresAt = null)
    {
        var link = new QuoteSignatureRequest(quote.Id, QuoteSignatureToken.Hash(token), locale, expiresAt ?? SalesFixtures.Now.AddHours(24));
        link.AssignTenant(Sales.TenantId);
        Signatures.Items.Add(link);
        return link;
    }

    public QuoteApprovalRequest AddApproval(Quote quote, int level, bool approved)
    {
        var request = new QuoteApprovalRequest(quote.Id, level, "sales_manager");
        request.AssignTenant(Sales.TenantId);
        if (approved)
        {
            request.Approve(Sales.UserId, SalesFixtures.Now);
        }

        Approvals.Items.Add(request);
        return request;
    }
}
