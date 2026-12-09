// <copyright file="AdventureParksDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Operating defaults of the adventure parks (the Laravel "config/adventure_parks.php").
/// </summary>
public static class AdventureParksDefaults
{
    /// <summary>Months between two annual EN 365 inspections.</summary>
    public const int AnnualInspectionMonths = 12;

    /// <summary>Days before a deadline the alerts start to warn.</summary>
    public const int AlertDays = 30;

    /// <summary>Longest signature image (characters of the data URI).</summary>
    public const int SignatureMaxLength = 700_000;

    /// <summary>Minutes the harnesses are held before and after a slot.</summary>
    public const int BufferMinutes = 15;

    /// <summary>Students per free accompanying teacher.</summary>
    public const int TeacherFreeRatio = 15;

    /// <summary>Free teachers per disabled student.</summary>
    public const int TeacherFreePerDisabled = 1;

    /// <summary>Seats of the picnic area.</summary>
    public const int PicnicCapacity = 60;

    /// <summary>VAT rate in percent of the invoice of a school trip.</summary>
    public const decimal SchoolVatRate = 10m;

    /// <summary>Version of the legal text of the waiver.</summary>
    public const string WaiverVersionId = "v1";

    /// <summary>Gets the colours of the wristbands, in the order they are given to new slots.</summary>
    public static IReadOnlyList<string> WristbandPalette { get; } = ["RED", "BLUE", "GREEN", "YELLOW", "ORANGE", "PURPLE", "PINK", "WHITE"];

    /// <summary>Gets the languages of the waiver.</summary>
    public static IReadOnlyList<string> WaiverLocales { get; } = ["it", "en", "de", "fr"];

    /// <summary>Gets the harness sizes that can be booked (UNIVERSAL belongs to the other equipment).</summary>
    public static IReadOnlyList<string> BookableSizes { get; } = [PpeSizes.Baby, PpeSizes.Junior, PpeSizes.Adult, PpeSizes.Xl];

    /// <summary>Gets the size table: the measures each harness size fits.</summary>
    public static IReadOnlyList<PpeSizeRange> SizeTable { get; } =
    [
        new(PpeSizes.Baby, 80, 110, 10, 25),
        new(PpeSizes.Junior, 110, 140, 20, 45),
        new(PpeSizes.Adult, 140, 190, 40, 100),
        new(PpeSizes.Xl, 170, 230, 90, 160),
    ];

    /// <summary>Gets the keys of the annual inspection checklist (EN 365).</summary>
    public static IReadOnlyList<string> AnnualCheckItems { get; } =
    [
        "webbing_wear", "stitching_integrity", "buckles_function", "labels_legible", "hardware_corrosion", "lanyard_condition",
        "energy_absorber_intact", "load_test",
    ];

    /// <summary>Gets the keys of the daily opening check of the courses (UNI EN 15567-2).</summary>
    public static IReadOnlyList<string> DailyCheckItems { get; } =
    [
        "cables_tension", "anchor_points", "platforms_decking", "safety_nets", "belay_lines", "signage", "first_aid_kit",
        "rescue_equipment", "weather_conditions", "communication_radios",
    ];
}
