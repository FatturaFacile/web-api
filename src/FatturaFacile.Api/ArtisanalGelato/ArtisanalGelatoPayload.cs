// <copyright file="ArtisanalGelatoPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Ingredients;
using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.ArtisanalGelato.Orders;
using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.ArtisanalGelato;

/// <summary>
/// Parses JSON request bodies into validated artisanal gelato commands.
/// </summary>
public static class ArtisanalGelatoPayload
{
    /// <summary>Reads <see cref="CalculateGanacheCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<CalculateGanacheCommand> GanacheAsync(
        JsonElement body,
        IValidator<CalculateGanacheCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rawLines = reader.ReadArray(body, "lines");
        Optional<IReadOnlyList<GanacheLineInput>?> lines = default;
        if (rawLines.HasValue)
        {
            if (rawLines.Value is null)
            {
                lines = new Optional<IReadOnlyList<GanacheLineInput>?>(value: null);
            }
            else
            {
                var parsed = new List<GanacheLineInput>(rawLines.Value.Count);
                for (var i = 0; i < rawLines.Value.Count; i++)
                {
                    var item = rawLines.Value[i];
                    var idx = i.ToString(CultureInfo.InvariantCulture);
                    var ing = reader.ReadGuid(item, "ingredient_id", $"lines.{idx}.ingredient_id");
                    var sub = reader.ReadGuid(item, "sub_recipe_id", $"lines.{idx}.sub_recipe_id");
                    var grams = reader.ReadDecimal(item, "grams", $"lines.{idx}.grams");
                    parsed.Add(new GanacheLineInput(ing.Value, sub.Value, grams.Value ?? 0m));
                }

                lines = new Optional<IReadOnlyList<GanacheLineInput>?>(parsed);
            }
        }

        Optional<GanacheTemperingInput?> tempering = default;
        if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("tempering", out var tempEl))
        {
            if (tempEl.ValueKind == JsonValueKind.Null)
            {
                tempering = new Optional<GanacheTemperingInput?>(value: null);
            }
            else if (tempEl.ValueKind == JsonValueKind.Object)
            {
                var melt = reader.ReadDecimal(tempEl, "melt", "tempering.melt");
                var cool = reader.ReadDecimal(tempEl, "cool", "tempering.cool");
                var work = reader.ReadDecimal(tempEl, "work", "tempering.work");
                tempering = new Optional<GanacheTemperingInput?>(new GanacheTemperingInput(melt.Value, cool.Value, work.Value));
            }
        }

        var command = new CalculateGanacheCommand
        {
            Code = reader.ReadString(body, "code"),
            BatchWeightGrams = reader.ReadDecimal(body, "batch_weight_grams"),
            Lines = lines,
            ChocolateType = reader.ReadString(body, "chocolate_type"),
            CocoaButterPercent = reader.ReadDecimal(body, "cocoa_butter_percent"),
            CocoaMassPercent = reader.ReadDecimal(body, "cocoa_mass_percent"),
            Tempering = tempering,
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="SaveGelatoIngredientCommand"/> from JSON.</summary>
    /// <param name="id">The optional ingredient identifier for updates.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<SaveGelatoIngredientCommand> IngredientAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveGelatoIngredientCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveGelatoIngredientCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadStringMap(body, "name"),
            Category = reader.ReadString(body, "category"),
            Pod = reader.ReadDecimal(body, "pod"),
            Pac = reader.ReadDecimal(body, "pac"),
            MilkFatPercent = reader.ReadDecimal(body, "milk_fat_percent"),
            OtherFatPercent = reader.ReadDecimal(body, "other_fat_percent"),
            SlngPercent = reader.ReadDecimal(body, "slng_percent"),
            TotalSolidsPercent = reader.ReadDecimal(body, "total_solids_percent"),
            WaterPercent = reader.ReadDecimal(body, "water_percent"),
            SugarPercent = reader.ReadDecimal(body, "sugar_percent"),
            SoluteClass = reader.ReadString(body, "solute_class"),
            FiberPercent = reader.ReadDecimal(body, "fiber_percent"),
            ProteinPercent = reader.ReadDecimal(body, "protein_percent"),
            KcalPer100g = reader.ReadDecimal(body, "kcal_per_100g"),
            CostPerKg = reader.ReadDecimal(body, "cost_per_kg"),
            Brix = reader.ReadDecimal(body, "brix"),
            CocoaButterPercent = reader.ReadDecimal(body, "cocoa_butter_percent"),
            CocoaMassPercent = reader.ReadDecimal(body, "cocoa_mass_percent"),
            Allergens = reader.ReadStringList(body, "allergens"),
            IsVegan = reader.ReadBoolean(body, "is_vegan"),
            IsDefrosted = reader.ReadBoolean(body, "is_defrosted"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            StockUnitGrams = reader.ReadDecimal(body, "stock_unit_grams"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="StartGelatoLotCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<StartGelatoLotCommand> StartLotAsync(
        JsonElement body,
        IValidator<StartGelatoLotCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rawConsumptions = reader.ReadArray(body, "consumptions");
        Optional<IReadOnlyList<GelatoLotConsumptionInput>?> consumptions = default;
        if (rawConsumptions.HasValue)
        {
            if (rawConsumptions.Value is null)
            {
                consumptions = new Optional<IReadOnlyList<GelatoLotConsumptionInput>?>(value: null);
            }
            else
            {
                var list = new List<GelatoLotConsumptionInput>(rawConsumptions.Value.Count);
                for (var i = 0; i < rawConsumptions.Value.Count; i++)
                {
                    var item = rawConsumptions.Value[i];
                    var idx = i.ToString(CultureInfo.InvariantCulture);
                    var ing = reader.ReadGuid(item, "ingredient_id", $"consumptions.{idx}.ingredient_id");
                    var src = reader.ReadGuid(item, "source_lot_id", $"consumptions.{idx}.source_lot_id");
                    var rawLot = reader.ReadString(item, "raw_lot_code", $"consumptions.{idx}.raw_lot_code");
                    var grams = reader.ReadDecimal(item, "grams", $"consumptions.{idx}.grams");
                    list.Add(new GelatoLotConsumptionInput(ing.Value, src.Value, rawLot.Value, grams.Value ?? 0m));
                }

                consumptions = new Optional<IReadOnlyList<GelatoLotConsumptionInput>?>(list);
            }
        }

        var command = new StartGelatoLotCommand
        {
            LotCode = reader.ReadString(body, "lot_code"),
            Kind = reader.ReadString(body, "kind"),
            Method = reader.ReadString(body, "method"),
            RecipeId = reader.ReadGuid(body, "recipe_id"),
            ParentLotId = reader.ReadGuid(body, "parent_lot_id"),
            Equipment = reader.ReadString(body, "equipment"),
            MixWeightGrams = reader.ReadDecimal(body, "mix_weight_grams"),
            MixVolumeLiters = reader.ReadDecimal(body, "mix_volume_liters"),
            Consumptions = consumptions,
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordGelatoHaccpReadingsCommand"/> from JSON.</summary>
    /// <param name="lotId">The lot identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<RecordGelatoHaccpReadingsCommand> HaccpAsync(
        Guid lotId,
        JsonElement body,
        IValidator<RecordGelatoHaccpReadingsCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rawReadings = reader.ReadArray(body, "readings");
        Optional<IReadOnlyList<GelatoHaccpReadingInput>?> readings = default;
        if (rawReadings.HasValue)
        {
            if (rawReadings.Value is null)
            {
                readings = new Optional<IReadOnlyList<GelatoHaccpReadingInput>?>(value: null);
            }
            else
            {
                var list = new List<GelatoHaccpReadingInput>(rawReadings.Value.Count);
                for (var i = 0; i < rawReadings.Value.Count; i++)
                {
                    var item = rawReadings.Value[i];
                    var idx = i.ToString(CultureInfo.InvariantCulture);
                    var atStr = reader.ReadString(item, "at", $"readings.{idx}.at");
                    DateTimeOffset? at = null;
                    if (!string.IsNullOrWhiteSpace(atStr.Value)
                        && DateTimeOffset.TryParse(atStr.Value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsedAt))
                    {
                        at = parsedAt;
                    }

                    var temp = reader.ReadDecimal(item, "temperature_celsius", $"readings.{idx}.temperature_celsius");
                    var phase = reader.ReadString(item, "phase", $"readings.{idx}.phase");
                    list.Add(new GelatoHaccpReadingInput(at, temp.Value, phase.Value));
                }

                readings = new Optional<IReadOnlyList<GelatoHaccpReadingInput>?>(list);
            }
        }

        var command = new RecordGelatoHaccpReadingsCommand
        {
            LotId = lotId,
            Readings = readings,
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="CompleteGelatoLotCommand"/> from JSON.</summary>
    /// <param name="lotId">The lot identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<CompleteGelatoLotCommand> CompleteLotAsync(
        Guid lotId,
        JsonElement body,
        IValidator<CompleteGelatoLotCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteGelatoLotCommand
        {
            LotId = lotId,
            GelatoVolumeLiters = reader.ReadDecimal(body, "gelato_volume_liters"),
            YieldGrams = reader.ReadDecimal(body, "yield_grams"),
            YieldTubs = reader.ReadInt(body, "yield_tubs"),
            AgingMinutes = reader.ReadInt(body, "aging_minutes"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="CreateGelatoOrderCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<CreateGelatoOrderCommand> CreateOrderAsync(
        JsonElement body,
        IValidator<CreateGelatoOrderCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rawComponents = reader.ReadArray(body, "components");
        Optional<IReadOnlyList<GelatoOrderComponentDto>?> components = default;
        if (rawComponents.HasValue)
        {
            if (rawComponents.Value is null)
            {
                components = new Optional<IReadOnlyList<GelatoOrderComponentDto>?>(value: null);
            }
            else
            {
                var list = new List<GelatoOrderComponentDto>(rawComponents.Value.Count);
                for (var i = 0; i < rawComponents.Value.Count; i++)
                {
                    var item = rawComponents.Value[i];
                    var idx = i.ToString(CultureInfo.InvariantCulture);
                    list.Add(new GelatoOrderComponentDto
                    {
                        RecipeId = reader.ReadGuid(item, "recipe_id", $"components.{idx}.recipe_id").Value,
                        Label = reader.ReadString(item, "label", $"components.{idx}.label").Value,
                        Grams = reader.ReadDecimal(item, "grams", $"components.{idx}.grams").Value,
                        Quantity = reader.ReadDecimal(item, "quantity", $"components.{idx}.quantity").Value,
                        UnitCost = reader.ReadDecimal(item, "unit_cost", $"components.{idx}.unit_cost").Value,
                    });
                }

                components = new Optional<IReadOnlyList<GelatoOrderComponentDto>?>(list);
            }
        }

        var command = new CreateGelatoOrderCommand
        {
            Kind = reader.ReadString(body, "kind"),
            CustomerName = reader.ReadString(body, "customer_name"),
            CustomerPhone = reader.ReadString(body, "customer_phone"),
            Components = components,
            TotalPrice = reader.ReadDecimal(body, "total_price"),
            PickupAt = reader.ReadDate(body, "pickup_at"),
            Notes = reader.ReadString(body, "notes"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="UpdateGelatoOrderStatusCommand"/> from JSON.</summary>
    /// <param name="orderId">The order identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<UpdateGelatoOrderStatusCommand> OrderStatusAsync(
        Guid orderId,
        JsonElement body,
        IValidator<UpdateGelatoOrderStatusCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateGelatoOrderStatusCommand
        {
            OrderId = orderId,
            Status = reader.ReadString(body, "status"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="SaveGelatoRecipeCommand"/> from JSON.</summary>
    /// <param name="id">The optional recipe identifier for updates.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<SaveGelatoRecipeCommand> SaveRecipeAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveGelatoRecipeCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadStringMap(body, "name"),
            Category = reader.ReadString(body, "category"),
            Kind = reader.ReadString(body, "kind"),
            BatchWeightGrams = reader.ReadDecimal(body, "batch_weight_grams"),
            ServingPortionGrams = reader.ReadDecimal(body, "serving_portion_grams"),
            TubWeightGrams = reader.ReadDecimal(body, "tub_weight_grams"),
            OverrunPercent = reader.ReadDecimal(body, "overrun_percent"),
            IsDefrosted = reader.ReadBoolean(body, "is_defrosted"),
            Lines = ReadRecipeLines(reader, body),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="BalanceGelatoRecipeCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<BalanceGelatoRecipeCommand> BalanceRecipeAsync(
        JsonElement body,
        IValidator<BalanceGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();

        Optional<GelatoAutoBalanceTargetsInput?> targets = default;
        if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("targets", out var targetsEl))
        {
            if (targetsEl.ValueKind == JsonValueKind.Null)
            {
                targets = new Optional<GelatoAutoBalanceTargetsInput?>(value: null);
            }
            else if (targetsEl.ValueKind == JsonValueKind.Object)
            {
                targets = new Optional<GelatoAutoBalanceTargetsInput?>(new GelatoAutoBalanceTargetsInput(
                    reader.ReadDecimal(targetsEl, "weight", "targets.weight").Value,
                    reader.ReadDecimal(targetsEl, "pod", "targets.pod").Value,
                    reader.ReadDecimal(targetsEl, "pac", "targets.pac").Value,
                    reader.ReadDecimal(targetsEl, "total_fat", "targets.total_fat").Value,
                    reader.ReadDecimal(targetsEl, "slng", "targets.slng").Value,
                    reader.ReadDecimal(targetsEl, "total_solids", "targets.total_solids").Value));
            }
        }

        var rawPool = reader.ReadArray(body, "pool");
        Optional<IReadOnlyList<GelatoAutoBalancePoolItemInput>?> pool = default;
        if (rawPool.HasValue)
        {
            if (rawPool.Value is null)
            {
                pool = new Optional<IReadOnlyList<GelatoAutoBalancePoolItemInput>?>(value: null);
            }
            else
            {
                var list = new List<GelatoAutoBalancePoolItemInput>(rawPool.Value.Count);
                for (var i = 0; i < rawPool.Value.Count; i++)
                {
                    var item = rawPool.Value[i];
                    var idx = i.ToString(CultureInfo.InvariantCulture);
                    list.Add(new GelatoAutoBalancePoolItemInput(
                        reader.ReadGuid(item, "ingredient_id", $"pool.{idx}.ingredient_id").Value,
                        reader.ReadDecimal(item, "min_grams", $"pool.{idx}.min_grams").Value,
                        reader.ReadDecimal(item, "max_grams", $"pool.{idx}.max_grams").Value));
                }

                pool = new Optional<IReadOnlyList<GelatoAutoBalancePoolItemInput>?>(list);
            }
        }

        var command = new BalanceGelatoRecipeCommand
        {
            Category = reader.ReadString(body, "category"),
            RecipeId = reader.ReadGuid(body, "recipe_id"),
            Lines = ReadRecipeLines(reader, body),
            OverrunPercent = reader.ReadDecimal(body, "overrun_percent"),
            MixDensity = reader.ReadDecimal(body, "mix_density"),
            ServingPortionGrams = reader.ReadDecimal(body, "serving_portion_grams"),
            TubWeightGrams = reader.ReadDecimal(body, "tub_weight_grams"),
            Targets = targets,
            Pool = pool,
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="CloneGelatoRecipeCommand"/> from JSON.</summary>
    /// <param name="sourceRecipeId">The source recipe identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<CloneGelatoRecipeCommand> CloneRecipeAsync(
        Guid sourceRecipeId,
        JsonElement body,
        IValidator<CloneGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloneGelatoRecipeCommand
        {
            SourceRecipeId = sourceRecipeId,
            Code = reader.ReadString(body, "code"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="ScaleGelatoRecipeCommand"/> from JSON.</summary>
    /// <param name="recipeId">The recipe identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<ScaleGelatoRecipeCommand> ScaleRecipeAsync(
        Guid recipeId,
        JsonElement body,
        IValidator<ScaleGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ScaleGelatoRecipeCommand
        {
            RecipeId = recipeId,
            BatchWeightGrams = reader.ReadDecimal(body, "batch_weight_grams"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="SaveGanacheSpecCommand"/> from JSON.</summary>
    /// <param name="recipeId">The recipe identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<SaveGanacheSpecCommand> SaveGanacheSpecAsync(
        Guid recipeId,
        JsonElement body,
        IValidator<SaveGanacheSpecCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveGanacheSpecCommand
        {
            RecipeId = recipeId,
            ChocolateType = reader.ReadString(body, "chocolate_type"),
            CocoaButterPercent = reader.ReadDecimal(body, "cocoa_butter_percent"),
            CocoaMassPercent = reader.ReadDecimal(body, "cocoa_mass_percent"),
            Tempering = ReadTempering(reader, body),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordScaleReadingCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<RecordScaleReadingCommand> ScaleReadingAsync(
        JsonElement body,
        IValidator<RecordScaleReadingCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordScaleReadingCommand
        {
            Grams = reader.ReadDecimal(body, "grams"),
            LotId = reader.ReadGuid(body, "lot_id"),
            IngredientId = reader.ReadGuid(body, "ingredient_id"),
            Device = reader.ReadString(body, "device"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="PublishGelatoShowcaseCommand"/> from JSON.</summary>
    /// <param name="locationKey">The showcase location key.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed command.</returns>
    public static Task<PublishGelatoShowcaseCommand> PublishShowcaseAsync(
        string locationKey,
        JsonElement body,
        IValidator<PublishGelatoShowcaseCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rawSlots = reader.ReadArray(body, "slots");
        Optional<IReadOnlyList<GelatoShowcaseSlotInput>?> slots = default;
        if (rawSlots.HasValue)
        {
            if (rawSlots.Value is null)
            {
                slots = new Optional<IReadOnlyList<GelatoShowcaseSlotInput>?>(value: null);
            }
            else
            {
                var list = new List<GelatoShowcaseSlotInput>(rawSlots.Value.Count);
                for (var i = 0; i < rawSlots.Value.Count; i++)
                {
                    var item = rawSlots.Value[i];
                    var idx = i.ToString(CultureInfo.InvariantCulture);
                    list.Add(new GelatoShowcaseSlotInput(
                        reader.ReadInt(item, "slot_number", $"slots.{idx}.slot_number").Value,
                        reader.ReadGuid(item, "recipe_id", $"slots.{idx}.recipe_id").Value));
                }

                slots = new Optional<IReadOnlyList<GelatoShowcaseSlotInput>?>(list);
            }
        }

        var command = new PublishGelatoShowcaseCommand
        {
            LocationKey = locationKey,
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Slots = slots,
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<GelatoRecipeLineInput>?> ReadRecipeLines(JsonFieldReader reader, JsonElement body)
    {
        var rawLines = reader.ReadArray(body, "lines");
        if (!rawLines.HasValue)
        {
            return default;
        }

        if (rawLines.Value is null)
        {
            return new Optional<IReadOnlyList<GelatoRecipeLineInput>?>(value: null);
        }

        var parsed = new List<GelatoRecipeLineInput>(rawLines.Value.Count);
        for (var i = 0; i < rawLines.Value.Count; i++)
        {
            var item = rawLines.Value[i];
            var idx = i.ToString(CultureInfo.InvariantCulture);
            var ing = reader.ReadGuid(item, "ingredient_id", $"lines.{idx}.ingredient_id");
            var sub = reader.ReadGuid(item, "sub_recipe_id", $"lines.{idx}.sub_recipe_id");
            var grams = reader.ReadDecimal(item, "grams", $"lines.{idx}.grams");
            parsed.Add(new GelatoRecipeLineInput(ing.Value, sub.Value, grams.Value ?? 0m));
        }

        return new Optional<IReadOnlyList<GelatoRecipeLineInput>?>(parsed);
    }

    private static Optional<GanacheTemperingInput?> ReadTempering(JsonFieldReader reader, JsonElement body)
    {
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("tempering", out var tempEl))
        {
            return default;
        }

        if (tempEl.ValueKind == JsonValueKind.Null)
        {
            return new Optional<GanacheTemperingInput?>(value: null);
        }

        if (tempEl.ValueKind != JsonValueKind.Object)
        {
            return default;
        }

        var melt = reader.ReadDecimal(tempEl, "melt", "tempering.melt");
        var cool = reader.ReadDecimal(tempEl, "cool", "tempering.cool");
        var work = reader.ReadDecimal(tempEl, "work", "tempering.work");
        return new Optional<GanacheTemperingInput?>(new GanacheTemperingInput(melt.Value, cool.Value, work.Value));
    }
}
