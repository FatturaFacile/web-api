// <copyright file="GelatoTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ArtisanalGelato;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeders and HTTP test helpers for the artisanal gelato module.
/// </summary>
public static class GelatoTestSupport
{
    /// <summary>The root route of the artisanal gelato endpoints.</summary>
    public const string Root = "/api/v1/gelato";

    /// <summary>Adds a member who is denied access to the "artisanal_gelato" module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant identifier.</param>
    /// <returns>The member e-mail address.</returns>
    public static Task<string> AddGelatoDeniedMemberAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDeniedCoreAsync(factory, tenant);
    }

    /// <summary>Seeds a global or tenant-scoped technical ingredient.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The owning tenant, or <see langword="null"/> for a global catalog item.</param>
    /// <param name="code">The ingredient code.</param>
    /// <param name="configure">Optional entity configuration.</param>
    /// <returns>The created ingredient identifier.</returns>
    public static Task<Guid> AddGelatoIngredientAsync(
        this ApiFactory factory,
        Guid? tenant,
        string code,
        Action<GelatoTechnicalIngredient>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new GelatoTechnicalIngredient
            {
                Code = code,
                NameJson = ArtisanalGelatoJson.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["it"] = code,
                    ["de"] = code,
                    ["fr"] = code,
                    ["en"] = code,
                }),
                Category = "SUGAR",
                WaterPercent = 0m,
                SugarPercent = 100m,
                SoluteClass = GelatoSoluteClasses.Sucrose,
                AllergensJson = "[]",
                IsActive = true,
            };
            configure?.Invoke(item);
            item.AssignTenant(tenant);
            _ = ctx.Set<GelatoTechnicalIngredient>().Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
    }

    /// <summary>Seeds a balanced recipe with optional lines.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant identifier.</param>
    /// <param name="code">The recipe code.</param>
    /// <param name="kind">The recipe kind.</param>
    /// <param name="foodCostPerKg">The food cost per kg.</param>
    /// <param name="lines">Optional recipe lines.</param>
    /// <returns>The created recipe identifier.</returns>
    public static Task<Guid> AddGelatoRecipeAsync(
        this ApiFactory factory,
        Guid tenant,
        string code,
        string kind = "base_mix",
        decimal foodCostPerKg = 4.50m,
        IReadOnlyList<(Guid? IngredientId, Guid? SubRecipeId, decimal Grams)>? lines = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var recipe = new GelatoBalancedRecipe
            {
                Code = code,
                NameJson = ArtisanalGelatoJson.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["it"] = code,
                    ["de"] = code,
                    ["fr"] = code,
                    ["en"] = code,
                }),
                Category = "DAIRY_CREAM",
                Kind = kind,
                FoodCostPerKg = foodCostPerKg,
                AllergensJson = "[\"milk\"]",
            };
            recipe.AssignTenant(tenant);
            _ = ctx.Set<GelatoBalancedRecipe>().Add(recipe);

            if (lines is not null)
            {
                for (var i = 0; i < lines.Count; i++)
                {
                    var line = new GelatoRecipeLine
                    {
                        RecipeId = recipe.Id,
                        IngredientId = lines[i].IngredientId,
                        SubRecipeId = lines[i].SubRecipeId,
                        Grams = lines[i].Grams,
                        Position = i,
                    };
                    line.AssignTenant(tenant);
                    _ = ctx.Set<GelatoRecipeLine>().Add(line);
                }
            }

            _ = await ctx.SaveChangesAsync();
            return recipe.Id;
        });
    }

    /// <summary>Seeds a primary warehouse, bin, stock item and quant for raw material deduction tests.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant identifier.</param>
    /// <param name="sku">The stock item SKU.</param>
    /// <param name="quantityOnHand">The initial quantity on hand.</param>
    /// <param name="lotNumber">The lot the stock belongs to; none when omitted.</param>
    /// <returns>The created stock item identifier.</returns>
    public static Task<Guid> AddGelatoStockItemAsync(
        this ApiFactory factory,
        Guid tenant,
        string sku,
        decimal quantityOnHand,
        string? lotNumber = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse($"WH-{sku}", $"Warehouse {sku}");
            warehouse.AssignTenant(tenant);
            _ = ctx.Set<Warehouse>().Add(warehouse);

            var zone = new WarehouseZone(warehouse.Id, $"Z-{sku}", "Storage");
            zone.AssignTenant(tenant);
            _ = ctx.Set<WarehouseZone>().Add(zone);

            var aisle = new WarehouseAisle(zone.Id, "A1");
            aisle.AssignTenant(tenant);
            _ = ctx.Set<WarehouseAisle>().Add(aisle);

            var rack = new WarehouseRack(aisle.Id, "R1");
            rack.AssignTenant(tenant);
            _ = ctx.Set<WarehouseRack>().Add(rack);

            var bin = new WarehouseBin(rack.Id, "B1", $"BIN-{sku}");
            bin.AssignTenant(tenant);
            _ = ctx.Set<WarehouseBin>().Add(bin);

            var category = new StockItemCategory($"CAT-{sku}", $"Cat {sku}");
            category.AssignTenant(tenant);
            _ = ctx.Set<StockItemCategory>().Add(category);

            var item = new StockItem(category.Id, sku, $"Item {sku}");
            item.AssignTenant(tenant);
            _ = ctx.Set<StockItem>().Add(item);

            StockLot? lot = null;
            if (lotNumber is not null)
            {
                lot = new StockLot(item.Id, lotNumber);
                lot.AssignTenant(tenant);
                _ = ctx.Set<StockLot>().Add(lot);
            }

            var quant = new StockQuant(bin.Id, item.Id, lot?.Id);
            quant.Add(quantityOnHand);
            quant.AssignTenant(tenant);
            _ = ctx.Set<StockQuant>().Add(quant);

            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
    }

    /// <summary>Reads the "data" property of a JSON response and asserts its HTTP status code.</summary>
    /// <param name="response">The HTTP response.</param>
    /// <param name="expected">The expected status code.</param>
    /// <returns>The cloned "data" element.</returns>
    public static Task<JsonElement> GelatoDataAsync(this HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReadDataAsync(response, expected);
    }

    private static async Task<JsonElement> ReadDataAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"Expected {expected} but got {response.StatusCode}: {body}");
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("data").Clone();
    }

    private static async Task<string> AddDeniedCoreAsync(ApiFactory factory, Guid tenant)
    {
        var (_, email) = await factory.AddMemberAsync(tenant, "GelatoDenied", TenantRoles.Member, "deny:artisanal_gelato");
        return email;
    }
}
