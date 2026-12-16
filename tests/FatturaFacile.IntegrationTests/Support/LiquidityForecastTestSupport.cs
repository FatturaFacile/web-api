// <copyright file="LiquidityForecastTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the liquidity forecast tests: balances and forecast items seeded straight into the database.</summary>
public static class LiquidityForecastTestSupport
{
    /// <summary>The currency of the test companies.</summary>
    public const string Currency = "CHF";

    /// <summary>The first day of the forecasts the tests ask for.</summary>
    public const string AsOf = "2027-01-10";

    /// <summary>The root of the module.</summary>
    public const string Root = "/api/v1/liquidity-planning";

    private const string Iban = "CH9300762011623852957";

    /// <summary>Seeds an active bank account with a balance.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="balance">The balance.</param>
    /// <returns>The identifier of the account.</returns>
    public static Task<Guid> AddBankBalanceAsync(this ApiFactory factory, Guid tenantId, decimal balance)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new BankAccount("Bank", Iban);
            account.AssignTenant(tenantId);
            account.Configure(Currency, glAccountId: null, isDefault: true, isActive: true);
            account.OpenWith(balance);
            _ = ctx.Set<BankAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
    }

    /// <summary>Seeds a manual forecast item.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="label">The label.</param>
    /// <param name="direction">The direction: inflow or outflow.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="firstDate">The first day.</param>
    /// <param name="frequency">The frequency.</param>
    /// <param name="tier">The reliability tier.</param>
    /// <returns>The identifier of the item.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a seeded item.")]
    public static Task<Guid> AddManualItemAsync(this ApiFactory factory, Guid tenantId, string label, string direction, decimal amount, DateOnly firstDate, string frequency = "once", string tier = "probable")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new ForecastManualItem { Label = label, Tier = tier, Category = "other", Direction = direction, Amount = amount, Currency = Currency, FirstDate = firstDate, Frequency = frequency };
            item.AssignTenant(tenantId);
            _ = ctx.Set<ForecastManualItem>().Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
    }

    /// <summary>Gets a property of an element as text.</summary>
    /// <param name="element">The element.</param>
    /// <param name="name">The property.</param>
    /// <returns>The text.</returns>
    public static string LpStr(this JsonElement element, string name) => element.GetProperty(name).GetString()!;

    /// <summary>Gets the days of a projection series.</summary>
    /// <param name="projection">The projection.</param>
    /// <param name="series">The series: daily or weekly.</param>
    /// <returns>The points.</returns>
    public static IReadOnlyList<JsonElement> LpPoints(this JsonElement projection, string series) => [.. projection.GetProperty(series).EnumerateArray()];
}
