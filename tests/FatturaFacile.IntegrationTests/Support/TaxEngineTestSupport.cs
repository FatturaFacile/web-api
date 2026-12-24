// <copyright file="TaxEngineTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds of the international tax engine HTTP tests.</summary>
public static class TaxEngineTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/tax-engine";

    /// <summary>Stores a ledger line of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="document">The document number.</param>
    /// <param name="day">The supply date.</param>
    /// <param name="net">The net amount in euro.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddTaxTransactionAsync(this ApiFactory factory, Guid tenant, string document, DateOnly day, decimal net, Action<TaxEngineTransaction>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new TaxEngineTransaction
            {
                DocumentNumber = document,
                TransactionDate = day,
                SupplyDate = day,
                SellerCountry = "IT",
                ShipToCountry = "DE",
                BuyerType = TaxBuyerTypes.Consumer,
                ProductGroup = TaxProductGroups.StandardGoods,
                Regime = TaxRegimes.OssUnion,
                VatCode = "IT-N7-OSS",
                TaxCategory = TaxCategories.Standard,
                NetAmount = net,
                NetAmountEur = net,
                VatRate = 19m,
                VatAmountEur = Math.Round(net * 0.19m, 2, MidpointRounding.AwayFromZero),
                LipeExcluded = true,
            };
            configure?.Invoke(row);
            row.AssignTenant(tenant);
            _ = ctx.Set<TaxEngineTransaction>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
    }
}
