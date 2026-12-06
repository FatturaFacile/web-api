// <copyright file="SalesFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable S107
public static class SalesFixtures
{
    public static DateOnly Today { get; } = new(2026, 6, 15);

    public static DateTime Now { get; } = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    public static QuoteLineInput Line(
        decimal quantity = 1m,
        decimal unitPrice = 100m,
        decimal taxRate = 22m,
        decimal? discount = null,
        string description = "Item",
        bool? optional = null,
        bool? selected = null,
        decimal? cost = null,
        decimal? labor = null,
        Guid? product = null,
        string? snapshot = null) =>
        new(
            product,
            description,
            quantity,
            unitPrice,
            taxRate,
            discount,
            cost,
            labor,
            snapshot is null ? null : JsonElement.Parse(snapshot),
            optional,
            selected);

    public static Quote Quote(
        string number = "QT-2026-0001",
        string status = QuoteStatus.Draft,
        DateOnly? date = null,
        DateOnly? validUntil = null,
        Guid? contact = null,
        Guid? tenant = null,
        int ageDays = 0)
    {
        var quote = new Quote(contact ?? Guid.NewGuid(), number, date ?? Today, "EUR");
        quote.StartGroup();
        quote.SetValidUntil(validUntil);
        if (!string.Equals(status, QuoteStatus.Draft, StringComparison.Ordinal))
        {
            quote.ChangeStatus(status);
        }

        quote.AssignTenant(tenant);
        quote.StampCreated(Now.AddDays(-ageDays), by: null);
        return quote;
    }

    public static QuoteItem Item(Quote quote, string description = "Line", int position = 0, decimal quantity = 1m, decimal unitPrice = 100m, decimal taxRate = 22m)
    {
        var item = new QuoteItem(quote.Id, description, quantity, unitPrice, taxRate);
        item.AssignTenant(quote.TenantId);
        item.SetPosition(position);
        item.SetAmounts(0m, quantity * unitPrice);
        return item;
    }
}
