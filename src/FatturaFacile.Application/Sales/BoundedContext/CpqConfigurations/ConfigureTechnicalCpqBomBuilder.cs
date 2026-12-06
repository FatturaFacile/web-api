// <copyright file="ConfigureTechnicalCpqBomBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;

/// <summary>
/// Builds a technical CPQ configuration (Laravel "ConfigureTechnicalCpqBomHandler"): checks the compatibility rules of the selected
/// options, explodes the super bill of materials into cost and list price, applies the discount and computes the margin.
/// </summary>
public sealed class ConfigureTechnicalCpqBomBuilder : ISbcRecordBuilder<ConfigureTechnicalCpqBomCommand, SbcCpqConfiguration>
{
    private const string VoltageOption = "voltage";
    private const string ChillerOption = "chiller";
    private const string ConflictMessage = "High-capacity chiller requires 400V 3-phase power supply.";
    private const decimal MaxDiscount = 50m;
    private const decimal DefaultDiscount = 5m;

    /// <inheritdoc/>
    public Task<SbcCpqConfiguration> BuildAsync(ConfigureTechnicalCpqBomCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var options = SbcJson.Raw(command.SelectedOptions.Value) ?? DefaultOptions().ToJsonString();
        var conflict = HasConflict(command.SelectedOptions.Value);
        var bom = JsonSerializer.Deserialize<JsonElement>(SbcJson.Raw(command.SuperBomItems.Value) ?? DefaultBom().ToJsonString());
        var cost = 0m;
        var price = 0m;
        foreach (var item in SbcJson.Items(bom))
        {
            var quantity = Math.Max(1m, SbcJson.Number(item, "qty", 1m));
            cost += quantity * SbcJson.Number(item, "unit_cost", 0m);
            price += quantity * SbcJson.Number(item, "unit_price", 0m);
        }

        var bomCost = SbcMoney.Normalize(cost);
        var listPrice = SbcMoney.Normalize(price);
        var discount = Math.Clamp(command.DiscountPct.Value ?? DefaultDiscount, 0m, MaxDiscount);
        var net = SbcMoney.ApplyCascadingDiscounts(listPrice, [discount]);
        var configuration = new SbcCpqConfiguration
        {
            DossierId = command.DossierId.Value,
            QuoteId = command.QuoteId.Value,
            ConfigurationCode = command.ConfigurationCode.Value ?? SbcCodes.Next("CFG-", 6),
            ProductFamily = command.ProductFamily.Value!,
            SelectedOptions = options,
            CompatibilityRulesEvaluated = SbcJson.Write(Rules(conflict)),
            HasConstraintConflict = conflict,
            ConflictMessages = SbcJson.Write(conflict ? new JsonArray(ConflictMessage) : []),
            SuperBomItems = SbcJson.Raw(bom),
            RoutingOperations = SbcJson.Raw(command.RoutingOperations.Value) ?? SbcJson.Write(DefaultRouting()),
            TotalBomCost = SbcMoney.ToCents(bomCost),
            ConfiguredListPrice = SbcMoney.ToCents(listPrice),
            NetConfiguredPrice = SbcMoney.ToCents(net),
            CalculatedMarginPct = SbcMoney.MarginPercentage(net, bomCost),
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            Status = conflict ? "conflict_blocked" : "validated",
        };
        return Task.FromResult(configuration);
    }

    private static bool HasConflict(JsonElement? options) =>
        string.Equals(SbcJson.Text(options, VoltageOption), "230V", StringComparison.Ordinal)
        && string.Equals(SbcJson.Text(options, ChillerOption), "high_capacity", StringComparison.Ordinal);

    private static JsonObject DefaultOptions() => new() { [VoltageOption] = "400V", [ChillerOption] = "high_capacity", ["plc"] = "siemens_s7" };

    private static JsonArray Rules(bool conflict) => new(
        new JsonObject { ["rule"] = "RULE_VOLTAGE_CHILLER_COMPAT", ["passed"] = !conflict },
        new JsonObject { ["rule"] = "RULE_PLC_SAFETY_INTERLOCK", ["passed"] = true });

    private static JsonArray DefaultBom() => new(
        BomItem("CMP-CHASSIS-400", 4200m, 6800m),
        BomItem("CMP-CHILLER-HC", 2800m, 4500m),
        BomItem("CMP-PLC-S7", 1500m, 2700m));

    private static JsonArray DefaultRouting() => new(
        new JsonObject { ["op"] = "10_ASSEMBLY", ["hours"] = 12 },
        new JsonObject { ["op"] = "20_FAT_CALIBRATION", ["hours"] = 4 });

    private static JsonObject BomItem(string sku, decimal cost, decimal price) =>
        new() { ["sku"] = sku, ["qty"] = 1, ["unit_cost"] = cost, ["unit_price"] = price };
}
