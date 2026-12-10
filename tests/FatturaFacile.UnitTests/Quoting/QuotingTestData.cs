// <copyright file="QuotingTestData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Quoting;

/// <summary>
/// Builders of the quotes, sections and lines of the quoting tests.
/// </summary>
internal static class QuotingTestData
{
    public static readonly Guid Tenant = Guid.NewGuid();

    public static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    public static CpqQuote Quote(string jurisdiction = "IT", string currency = "EUR", decimal headerDiscount = 0m, decimal? minMargin = null, int sequence = 1, string customer = "Acme")
    {
        var quote = new CpqQuote(CpqQuoteNumberText(sequence), "OFF", 2026, sequence);
        quote.AssignTenant(Tenant);
        quote.StartChain();
        quote.SetHeader(new CpqQuoteHeader
        {
            Jurisdiction = jurisdiction,
            Currency = currency,
            HeaderDiscountPercent = headerDiscount,
            MinMarginPercent = minMargin,
            CustomerName = customer,
        });
        return quote;
    }

    public static CpqQuoteSection Section(CpqQuote quote, string title, decimal discount = 0m, int order = 0)
    {
        var section = new CpqQuoteSection(quote.Id, title);
        section.AssignTenant(quote.TenantId);
        section.SetContent(null, pageBreakBefore: false, discount);
        section.MoveTo(order);
        return section;
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder with optional parameters.")]
    public static CpqQuoteLine Line(
        CpqQuote quote,
        string description,
        decimal quantity = 1m,
        decimal price = 0m,
        decimal cost = 0m,
        decimal tax = 0m,
        Guid? sectionId = null,
        int order = 0,
        string type = CpqLineTypes.Product,
        string mode = CpqSelectionModes.Mandatory,
        bool isDefault = true,
        Guid? productId = null,
        string? tiers = null,
        decimal discountPercent = 0m,
        string? group = null)
    {
        var line = new CpqQuoteLine(quote.Id, type, description);
        line.AssignTenant(quote.TenantId);
        line.SetValues(new CpqQuoteLineValues
        {
            SelectionMode = mode,
            AlternativeGroup = group,
            IsDefaultSelected = isDefault,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = price,
            UnitCost = cost,
            DiscountPercent = discountPercent,
            TaxRate = tax,
            TierPrices = tiers,
            Uom = "EA",
        });
        line.Place(sectionId, order);
        return line;
    }

    private static string CpqQuoteNumberText(int sequence) => "OFF-2026-" + sequence.ToString("00000", CultureInfo.InvariantCulture) + ".01";
}
