// <copyright file="BeekeepingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Factory methods for the beekeeping errors.
/// </summary>
public static class BeekeepingErrors
{
    /// <summary>The apiary does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ApiaryNotFound() =>
        new("beekeeping_apiary_not_found", "The apiary does not exist.", parameters: null);

    /// <summary>The hive does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException HiveNotFound() =>
        new("beekeeping_hive_not_found", "The hive does not exist.", parameters: null);

    /// <summary>The apiary code is already taken in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ApiaryCodeTaken() =>
        RequestValidationException.ForField("code", "The code has already been taken.");

    /// <summary>The hive code is already taken in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException HiveCodeTaken() =>
        RequestValidationException.ForField("code", "The code has already been taken.");

    /// <summary>The referenced apiary does not exist in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException UnknownApiary() =>
        RequestValidationException.ForField("apiary_id", "The selected apiary id is invalid.");

    /// <summary>A referenced hive does not exist in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException UnknownHive() =>
        RequestValidationException.ForField("hive_ids", "The selected hive ids are invalid.");

    /// <summary>An apiary with hives cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ApiaryHasHives() =>
        new("apiary_has_hives", "An apiary with hives cannot be deleted.");

    /// <summary>A batch inspection lacks the apiary or the hives.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException BatchInspectionIncomplete() =>
        new("batch_inspection_incomplete", "A batch inspection needs the apiary and its hives.");

    /// <summary>No honey super may be placed during the withdrawal period.</summary>
    /// <param name="hive">The hive code.</param>
    /// <param name="until">The end of the withdrawal.</param>
    /// <param name="product">The product code.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SupersBlocked(string hive, DateOnly until, string product) =>
        new(
            "supers_blocked_by_withdrawal",
            "Honey supers cannot be placed during the withdrawal period.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["hive"] = hive,
                ["until"] = until.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["product"] = product,
            });

    /// <summary>The movement does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MovementNotFound() =>
        new("beekeeping_movement_not_found", "The movement does not exist.", parameters: null);

    /// <summary>A partial treatment lacks its hives.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException TreatmentHivesRequired() =>
        new("treatment_hives_required", "Select the treated hives.");

    /// <summary>A treated hive stands in another apiary.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException TreatmentHiveOutsideApiary() =>
        new("treatment_hive_outside_apiary", "A treated hive does not belong to the apiary.");

    /// <summary>A nomadism movement lacks its destination.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MovementDestinationRequired() =>
        new("movement_destination_required", "A nomadism movement needs a destination.");

    /// <summary>A nomadism movement lacks the target flora.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MovementFloraRequired() =>
        new("movement_flora_required", "A nomadism movement needs the target flora.");

    /// <summary>A sale or purchase lacks the counterpart.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MovementCounterpartRequired() =>
        new("movement_counterpart_required", "A sale or purchase needs the counterpart.");

    /// <summary>Origin and destination are the same apiary.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MovementSameApiary() =>
        new("movement_same_apiary", "Origin and destination are the same apiary.");

    /// <summary>The movement cannot change to the requested status.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MovementInvalidTransition() =>
        new("movement_invalid_transition", "The movement cannot change to that status.");

    /// <summary>The regime does not exist in the country.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException TaxRegimeInvalid() =>
        new("tax_regime_invalid", "The regime does not exist in this country.");

    /// <summary>The origin apiary holds fewer hives than the movement.</summary>
    /// <param name="available">The hives of the apiary.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MovementQuantityExceedsHives(int available) =>
        new(
            "movement_quantity_exceeds_hives",
            "The origin apiary does not hold that many hives.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["available"] = available });

    /// <summary>No honey may be harvested during the withdrawal period.</summary>
    /// <param name="hives">The locked hive codes.</param>
    /// <param name="until">The end of the last withdrawal.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException HarvestBlocked(string hives, DateOnly until) =>
        new(
            "harvest_blocked_by_withdrawal",
            "Honey cannot be harvested during the withdrawal period.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["hives"] = hives,
                ["until"] = until.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            });

    /// <summary>The extraction batch does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException BatchNotFound() =>
        new("beekeeping_batch_not_found", "The extraction batch does not exist.", parameters: null);

    /// <summary>The super intake does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException IntakeNotFound() =>
        new("beekeeping_intake_not_found", "The super intake does not exist.", parameters: null);

    /// <summary>No jar lot has the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException JarLotNotFound() =>
        new("jar_lot_not_found", "Unknown jar lot.", parameters: null);

    /// <summary>A super intake already belongs to a batch.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException IntakeAlreadyExtracted() =>
        new("intake_already_extracted", "A super intake already belongs to a batch.");

    /// <summary>The supers differ in origin and the batch origin was not chosen.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException IntakeOriginMixed() =>
        new("intake_origin_mixed", "The supers have different botanical origins: choose the origin of the batch.");

    /// <summary>The batch exceeds a statutory limit.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException BatchNotMarketable() =>
        new("batch_not_marketable", "The batch exceeds a statutory limit and cannot be jarred as honey.");

    /// <summary>The batch holds less honey than the run needs.</summary>
    /// <param name="remaining">The honey left in kilograms.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException BatchExhausted(decimal remaining) =>
        new(
            "batch_exhausted",
            "The batch does not hold enough honey for this run.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["remaining"] = remaining.ToString("0.00", CultureInfo.InvariantCulture) });

    /// <summary>The census declaration does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CensusNotFound() =>
        new("beekeeping_census_not_found", "The census declaration does not exist.", parameters: null);

    /// <summary>A submitted census cannot change.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CensusSubmitted() =>
        new("census_submitted", "The census of this year was already submitted.");

    /// <summary>A forward trace lacks its type or identifier.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException TraceReferenceRequired() =>
        new("trace_reference_required", "A forward trace needs a type (apiary, batch, intake) and an id.");
}
