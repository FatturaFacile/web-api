// <copyright file="AdventureParksErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// The problems of the adventure parks.
/// </summary>
public static class AdventureParksErrors
{
    /// <summary>The item does not exist.</summary>
    public const string PpeNotFound = "adventure_parks_ppe_not_found";

    /// <summary>The workshop does not exist.</summary>
    public const string WorkshopNotFound = "adventure_parks_workshop_not_found";

    /// <summary>The serial code is already registered.</summary>
    public const string SerialTaken = "adventure_parks_serial_taken";

    /// <summary>A maximum is below its minimum.</summary>
    public const string RangeInvalid = "adventure_parks_range_invalid";

    /// <summary>The item is out with a visitor.</summary>
    public const string PpeInUse = "ppe_in_use";

    /// <summary>The company already has a workshop with the code.</summary>
    public const string WorkshopCodeTaken = "workshop_code_taken";

    /// <summary>A standard workshop cannot be deleted.</summary>
    public const string WorkshopGlobal = "workshop_global";

    /// <summary>A school booking uses the workshop.</summary>
    public const string WorkshopInUse = "workshop_in_use";

    /// <summary>Builds the unknown item problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Ppe() => new(PpeNotFound, "PPE item not found.", parameters: null);

    /// <summary>Builds the unknown workshop problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Workshop() => new(WorkshopNotFound, "Workshop not found.", parameters: null);

    /// <summary>Builds the duplicate serial code problem.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Serial() => new(SerialTaken, "serial_code", "The serial code has already been taken.");

    /// <summary>Builds the inverted range problem.</summary>
    /// <param name="field">The maximum field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Range(string field) => new(RangeInvalid, field, "The maximum must be greater than or equal to the minimum.");

    /// <summary>Builds the refusal to delete a rented item.</summary>
    /// <param name="serialCode">The serial code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException InUse(string serialCode) =>
        new(PpeInUse, "The PPE is out with a visitor and cannot be deleted.", Context("serial_code", serialCode));

    /// <summary>Builds the duplicate workshop code refusal.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException CodeTaken(string code) => new(WorkshopCodeTaken, "A workshop with this code already exists.", Context("code", code));

    /// <summary>Builds the refusal to delete a standard workshop.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException Global(string code) =>
        new(WorkshopGlobal, "A standard workshop cannot be deleted: change it to get your own copy and deactivate that.", Context("code", code));

    /// <summary>Builds the refusal to delete a booked workshop.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException Booked(string code) => new(WorkshopInUse, "The workshop is used by a school booking.", Context("code", code));

    private static Dictionary<string, object?> Context(string key, object value) => new(StringComparer.Ordinal) { [key] = value };
}
