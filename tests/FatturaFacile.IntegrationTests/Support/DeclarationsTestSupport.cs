// <copyright file="DeclarationsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the declarations of intent integration tests.
/// </summary>
public static class DeclarationsTestSupport
{
    public const string Root = "/api/v1/invoicing/declarations-of-intent";

    public static object Body(Guid contact, string protocol = "12345678901234567-000001", string direction = "received", int year = 2026, decimal plafond = 10000m)
    {
        var text = year.ToString(CultureInfo.InvariantCulture);
        return new
        {
            contact_id = contact,
            direction,
            protocol_number = protocol,
            receipt_date = text + "-01-10",
            year,
            plafond_amount = plafond,
            valid_from = text + "-01-01",
            valid_to = text + "-12-31",
            notes = "note",
        };
    }

    public static Task ConsumeAsync(this ApiFactory factory, string declarationId, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var id = Guid.Parse(declarationId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var declaration = await ctx.Set<DeclarationOfIntent>().IgnoreQueryFilters().SingleAsync(d => d.Id == id);
            declaration.Consume(amount);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }
}
