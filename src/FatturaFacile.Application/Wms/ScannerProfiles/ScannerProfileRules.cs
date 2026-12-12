// <copyright file="ScannerProfileRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// The field rules of a scanner profile (the Laravel "ScannerProfileRequest").
/// </summary>
public static class ScannerProfileRules
{
    private const int DescriptionMaxLength = ScannerProfile.DescriptionMaxLength;
    private const int TextMaxLength = 200;
    private const int SymbologyLimit = 30;
    private const int VibrationLimit = 10;
    private static readonly string[] Sessions = ["S0", "S1", "S2", "S3"];
    private static readonly string[] Leds = ["green", "amber", "red", "off"];

    /// <summary>
    /// Checks the fields shared by the create and the update.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the profile is being created; the code, the name and the driver are then required.</param>
    public static void Check(ICollection<ValidationFailure> failures, IScannerProfileBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, ScannerProfile.CodeMaxLength);
        WmsRules.CodeFormat(failures, "code", body.Code);
        ContractRules.Text(failures, "name", body.Name, presence, ScannerProfile.NameMaxLength);
        ContractRules.OneOf(failures, "vendor_driver", body.VendorDriver, presence, WmsScannerDrivers.All);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, DescriptionMaxLength);
        CheckConfig(failures, body);
        CheckSymbologies(failures, body);
        CheckFeedbackRules(failures, body);
        CheckWedge(failures, body);
        ContractRules.OneOf(failures, "conflict_policy", body.ConflictPolicy, Presence.Optional, WmsScanConflictPolicies.All);
    }

    private static void CheckConfig(ICollection<ValidationFailure> failures, IScannerProfileBody body)
    {
        if (WmsJsonRules.ObjectOf(failures, "config", body.Config) is not { } config)
        {
            return;
        }

        WmsJsonRules.Text(failures, "config", config, "action", TextMaxLength);
        WmsJsonRules.Text(failures, "config", config, "category", TextMaxLength);
        WmsJsonRules.Text(failures, "config", config, "data_extra", TextMaxLength);
        WmsJsonRules.Whole(failures, "config", config, "intent_delivery", 0, 2);
        WmsJsonRules.Text(failures, "config", config, "scanner_selection", 40);
        WmsJsonRules.Whole(failures, "config", config, "antenna_power_dbm", 0, 33);
        WmsJsonRules.OneOf(failures, "config", config, "session", Sessions);
        WmsJsonRules.Whole(failures, "config", config, "rssi_threshold_dbm", -100, 0);
        WmsJsonRules.Whole(failures, "config", config, "dedup_window_ms", 0, 60000);
        WmsJsonRules.Boolean(failures, "config", config, "torch");
        WmsJsonRules.Whole(failures, "config", config, "scan_interval_ms", 50, 5000);
    }

    private static void CheckSymbologies(ICollection<ValidationFailure> failures, IScannerProfileBody body)
    {
        if (body.Symbologies.Value is not { } symbologies)
        {
            return;
        }

        if (symbologies.Count > SymbologyLimit)
        {
            ContractRules.Add(failures, "symbologies", "The symbologies field must not have more than 30 items.");
        }

        for (var index = 0; index < symbologies.Count; index++)
        {
            if (!ScannerSymbologies.All.Contains(symbologies[index], StringComparer.Ordinal))
            {
                var field = "symbologies." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
            }
        }
    }

    private static void CheckFeedbackRules(ICollection<ValidationFailure> failures, IScannerProfileBody body)
    {
        if (WmsJsonRules.ObjectOf(failures, "feedback_rules", body.FeedbackRules) is not { } rules)
        {
            return;
        }

        using var signals = rules.EnumerateObject();
        foreach (var signal in signals)
        {
            var path = "feedback_rules." + signal.Name;
            if (signal.Value.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            if (signal.Value.ValueKind != JsonValueKind.Object)
            {
                ContractRules.Add(failures, path, $"The {ContractRules.Label(path)} field must be an array.");
                continue;
            }

            WmsJsonRules.Text(failures, path, signal.Value, "beep", 40);
            CheckVibration(failures, path, signal.Value);
            WmsJsonRules.OneOf(failures, path, signal.Value, "led", Leds);
            WmsJsonRules.Whole(failures, path, signal.Value, "duration_ms", 0, 5000);
        }
    }

    private static void CheckVibration(ICollection<ValidationFailure> failures, string path, JsonElement rule)
    {
        if (!WmsJsonRules.TryGet(rule, "vibrate_ms", out var vibration))
        {
            return;
        }

        var field = path + ".vibrate_ms";
        if (vibration.ValueKind != JsonValueKind.Array)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an array.");
            return;
        }

        if (vibration.GetArrayLength() > VibrationLimit)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not have more than {VibrationLimit} items.");
        }

        var index = 0;
        using var pulses = vibration.EnumerateArray();
        foreach (var pulse in pulses)
        {
            WmsJsonRules.Whole(failures, field + "." + index.ToString(CultureInfo.InvariantCulture), pulse, 10, 2000);
            index++;
        }
    }

    private static void CheckWedge(ICollection<ValidationFailure> failures, IScannerProfileBody body)
    {
        if (WmsJsonRules.ObjectOf(failures, "wedge", body.Wedge) is not { } wedge)
        {
            return;
        }

        WmsJsonRules.Text(failures, "wedge", wedge, "prefix", 10);
        WmsJsonRules.Text(failures, "wedge", wedge, "suffix", 10);
        WmsJsonRules.Whole(failures, "wedge", wedge, "inter_char_ms", 5, 500);
        WmsJsonRules.Whole(failures, "wedge", wedge, "min_length", 1, 50);
    }
}
