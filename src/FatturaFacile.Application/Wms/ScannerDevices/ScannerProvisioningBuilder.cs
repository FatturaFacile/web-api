// <copyright file="ScannerProvisioningBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.ScannerProfiles;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Builds the provisioning payload a terminal loads to configure itself: the Zebra DataWedge profile (SET_CONFIG intent), the
/// Honeywell Data Collection claim, the Datalogic DecodeWedge settings, the UHF RFID reader settings, the camera settings of a
/// phone or the keyboard wedge settings of a browser terminal (Laravel "ScannerProvisioningBuilder"). The values of the profile
/// override the defaults of the driver, key by key; a list of the profile replaces the default list as a whole.
/// </summary>
public static class ScannerProvisioningBuilder
{
    /// <summary>
    /// Builds the payload of a device.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="profile">The profile of the device, if any.</param>
    /// <param name="now">The current time, in UTC.</param>
    /// <returns>The payload with its file name and checksum.</returns>
    public static ScannerProvisioningDto Build(ScannerDevice device, ScannerProfile? profile, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(device);
        var driver = WmsScannerDrivers.All.Contains(device.VendorDriver, StringComparer.Ordinal) ? device.VendorDriver : WmsScannerDrivers.KeyboardWedge;
        var config = Merge(Defaults(driver), profile is null ? [] : WmsJsonText.ToObject(profile.ConfigJson));
        var symbologies = (profile is null ? null : WmsJsonText.ToOptionalList(profile.SymbologiesJson)) ?? ScannerSymbologies.Defaults;
        var feedback = Merge(DefaultFeedback(), profile is null ? [] : WmsJsonText.ToObject(profile.FeedbackRulesJson));
        var name = "FFWMS_" + Sanitize(profile?.Code ?? device.DeviceUid);
        var (format, payload) = driver switch
        {
            WmsScannerDrivers.ZebraDatawedge => ("datawedge_set_config", DataWedge(name, config, symbologies, feedback)),
            WmsScannerDrivers.HoneywellMobility => ("honeywell_claim_scanner", Honeywell(name, config, symbologies, feedback)),
            WmsScannerDrivers.DatalogicSdk => ("datalogic_decodewedge", Datalogic(name, config, symbologies, feedback)),
            WmsScannerDrivers.UhfRfidReader => ("uhf_rfid_settings", new JsonObject { ["reader"] = config, ["feedback"] = feedback }),
            WmsScannerDrivers.MobileCamera => ("camera_settings", new JsonObject { ["camera"] = config, ["symbologies"] = ToArray(symbologies), ["feedback"] = feedback }),
            _ => ("keyboard_wedge", Wedge(config, profile, feedback)),
        };
        var checksum = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload.ToJsonString())));
        return new ScannerProvisioningDto(driver, format, name, name.ToLowerInvariant() + ".json", device.DeviceUid, payload, checksum, now);
    }

    /// <summary>Gets the default configuration of a driver.</summary>
    /// <param name="driver">The driver.</param>
    /// <returns>The configuration.</returns>
    public static JsonObject Defaults(string driver)
    {
        var intent = new JsonObject { ["action"] = WmsScanningDefaults.IntentAction, ["category"] = WmsScanningDefaults.IntentCategory };
        return driver switch
        {
            WmsScannerDrivers.ZebraDatawedge => Extend(intent, new JsonObject { ["intent_delivery"] = 2, ["scanner_selection"] = "auto", ["data_extra"] = "com.symbol.datawedge.data_string", ["label_type_extra"] = "com.symbol.datawedge.label_type", ["keystroke_output"] = false }),
            WmsScannerDrivers.HoneywellMobility => Extend(intent, new JsonObject { ["scanner"] = "dcs.scanner.imager", ["data_extra"] = "data", ["code_id_extra"] = "codeId", ["aim_id_extra"] = "aimId", ["trigger_mode"] = "auto_control" }),
            WmsScannerDrivers.DatalogicSdk => Extend(intent, new JsonObject { ["data_extra"] = "com.datalogic.decode.intentwedge.barcode_string", ["type_extra"] = "com.datalogic.decode.intentwedge.barcode_type", ["enable_decodewedge"] = true }),
            WmsScannerDrivers.UhfRfidReader => new JsonObject { ["antenna_power_dbm"] = 27, ["session"] = "S1", ["rssi_threshold_dbm"] = -70, ["dedup_window_ms"] = 1500, ["q_value"] = 4, ["report_mode"] = "bulk", ["tag_filter"] = new JsonArray("sgtin-96", "sscc-96") },
            WmsScannerDrivers.MobileCamera => new JsonObject { ["facing"] = "back", ["torch"] = false, ["autofocus"] = true, ["resolution"] = "1280x720", ["scan_interval_ms"] = 250, ["continuous"] = true },
            _ => new JsonObject { ["prefix"] = string.Empty, ["suffix"] = "Enter", ["inter_char_ms"] = 35, ["min_length"] = 4 },
        };
    }

    /// <summary>Gets the default feedback rules.</summary>
    /// <returns>The rules.</returns>
    public static JsonObject DefaultFeedback() =>
        new()
        {
            ["success"] = new JsonObject { ["beep"] = "chime_high", ["vibrate_ms"] = new JsonArray(80), ["led"] = "green", ["duration_ms"] = 150 },
            ["warning"] = new JsonObject { ["beep"] = "beep_double", ["vibrate_ms"] = new JsonArray(150, 80, 150), ["led"] = "amber", ["duration_ms"] = 400 },
            ["error"] = new JsonObject { ["beep"] = "buzz_low", ["vibrate_ms"] = new JsonArray(400, 120, 400, 120, 400), ["led"] = "red", ["duration_ms"] = 900 },
        };

    private static JsonObject DataWedge(string name, JsonObject config, IReadOnlyList<string> symbologies, JsonObject feedback)
    {
        var decoders = new JsonObject();
        foreach (var (symbology, parameter) in ScannerSymbologies.Decoders)
        {
            var enabled = symbologies.Contains(symbology, StringComparer.Ordinal) || string.Equals(decoders[parameter]?.ToString(), "true", StringComparison.Ordinal);
            decoders[parameter] = enabled ? "true" : "false";
        }

        var barcode = decoders.DeepClone().AsObject();
        barcode["scanner_selection"] = Text(config, "scanner_selection");
        barcode["decode_haptic_feedback"] = Vibrates(feedback, "success") ? "true" : "false";
        barcode["decode_audio_feedback_uri"] = string.Empty;
        var setConfig = new JsonObject
        {
            ["PROFILE_NAME"] = name,
            ["PROFILE_ENABLED"] = "true",
            ["CONFIG_MODE"] = "CREATE_IF_NOT_EXIST",
            ["APP_LIST"] = new JsonArray(new JsonObject { ["PACKAGE_NAME"] = WmsScanningDefaults.ApplicationPackage, ["ACTIVITY_LIST"] = new JsonArray("*") }),
            ["PLUGIN_CONFIG"] = new JsonArray(
                new JsonObject { ["PLUGIN_NAME"] = "BARCODE", ["RESET_CONFIG"] = "true", ["PARAM_LIST"] = barcode },
                new JsonObject
                {
                    ["PLUGIN_NAME"] = "INTENT",
                    ["RESET_CONFIG"] = "true",
                    ["PARAM_LIST"] = new JsonObject
                    {
                        ["intent_output_enabled"] = "true",
                        ["intent_action"] = Text(config, "action"),
                        ["intent_category"] = Text(config, "category"),
                        ["intent_delivery"] = Text(config, "intent_delivery"),
                    },
                },
                new JsonObject { ["PLUGIN_NAME"] = "KEYSTROKE", ["PARAM_LIST"] = new JsonObject { ["keystroke_output_enabled"] = Flag(config, "keystroke_output") ? "true" : "false" } }),
        };
        return new JsonObject
        {
            ["action"] = "com.symbol.datawedge.api.ACTION",
            ["extras"] = new JsonObject { ["com.symbol.datawedge.api.SET_CONFIG"] = setConfig },
            ["receiver"] = new JsonObject { ["action"] = Text(config, "action"), ["data_extra"] = Text(config, "data_extra"), ["label_type_extra"] = Text(config, "label_type_extra") },
        };
    }

    private static JsonObject Honeywell(string name, JsonObject config, IReadOnlyList<string> symbologies, JsonObject feedback)
    {
        bool Has(string symbology) => symbologies.Contains(symbology, StringComparer.Ordinal);
        return new JsonObject
        {
            ["action"] = "com.honeywell.aidc.action.ACTION_CLAIM_SCANNER",
            ["extras"] = new JsonObject
            {
                ["com.honeywell.aidc.extra.EXTRA_SCANNER"] = Text(config, "scanner"),
                ["com.honeywell.aidc.extra.EXTRA_PROFILE"] = name,
                ["com.honeywell.aidc.extra.EXTRA_PROPERTIES"] = new JsonObject
                {
                    ["DPR_DATA_INTENT"] = true,
                    ["DPR_DATA_INTENT_ACTION"] = Text(config, "action"),
                    ["TRIG_AUTO_MODE_TIMEOUT"] = 0,
                    ["TRIG_CONTROL_MODE"] = Text(config, "trigger_mode"),
                    ["DEC_EAN13_ENABLED"] = Has("ean13"),
                    ["DEC_EAN8_ENABLED"] = Has("ean8"),
                    ["DEC_UPCA_ENABLE"] = Has("upca"),
                    ["DEC_CODE128_ENABLED"] = Has("code128") || Has("gs1_128"),
                    ["DEC_CODE39_ENABLED"] = Has("code39"),
                    ["DEC_DATAMATRIX_ENABLED"] = Has("datamatrix") || Has("gs1_datamatrix"),
                    ["DEC_QR_ENABLED"] = Has("qr"),
                    ["DEC_PDF417_ENABLED"] = Has("pdf417"),
                    ["DEC_GS1_128_ENABLED"] = Has("gs1_128"),
                    ["DEC_GS1_DATABAR_ENABLED"] = Has("gs1_databar"),
                    ["NOTIFY_GOOD_READ_ENABLED"] = Text(feedback["success"], "beep").Length > 0,
                    ["NOTIFY_BAD_READ_ENABLED"] = Text(feedback["error"], "beep").Length > 0,
                },
            },
            ["receiver"] = new JsonObject { ["action"] = Text(config, "action"), ["data_extra"] = Text(config, "data_extra"), ["code_id_extra"] = Text(config, "code_id_extra"), ["aim_id_extra"] = Text(config, "aim_id_extra") },
        };
    }

    private static JsonObject Datalogic(string name, JsonObject config, IReadOnlyList<string> symbologies, JsonObject feedback) =>
        new()
        {
            ["profile"] = name,
            ["decodewedge"] = new JsonObject
            {
                ["enabled"] = Flag(config, "enable_decodewedge"),
                ["output"] = "intent",
                ["intent_action"] = Text(config, "action"),
                ["intent_category"] = Text(config, "category"),
                ["data_extra"] = Text(config, "data_extra"),
                ["type_extra"] = Text(config, "type_extra"),
            },
            ["symbologies"] = ToArray(symbologies),
            ["good_read_feedback"] = Read(feedback, "success", "green"),
            ["bad_read_feedback"] = Read(feedback, "error", "red"),
        };

    private static JsonObject Wedge(JsonObject config, ScannerProfile? profile, JsonObject feedback)
    {
        var wedge = config.DeepClone().AsObject();
        foreach (var (key, value) in profile is null ? [] : WmsJsonText.ToObject(profile.WedgeJson))
        {
            wedge[key] = value?.DeepClone();
        }

        return new JsonObject { ["wedge"] = wedge, ["feedback"] = feedback };
    }

    private static JsonObject Read(JsonObject feedback, string signal, string led) =>
        new()
        {
            ["sound"] = Text(feedback[signal], "beep").Length > 0,
            ["vibrate"] = Vibrates(feedback, signal),
            ["led"] = Text(feedback[signal], "led") is { Length: > 0 } text ? text : led,
        };

    private static bool Vibrates(JsonObject feedback, string signal) => feedback[signal]?["vibrate_ms"] is JsonArray { Count: > 0 };

    private static JsonArray ToArray(IEnumerable<string> values) => [.. values.Select(v => JsonValue.Create(v))];

    private static JsonObject Extend(JsonObject first, JsonObject second)
    {
        var merged = first.DeepClone().AsObject();
        foreach (var (key, value) in second)
        {
            merged[key] = value?.DeepClone();
        }

        return merged;
    }

    private static JsonObject Merge(JsonObject defaults, JsonObject overrides)
    {
        var merged = defaults.DeepClone().AsObject();
        foreach (var (key, value) in overrides)
        {
            if (value is null)
            {
                continue;
            }

            merged[key] = value is JsonObject over && merged[key] is JsonObject under ? Merge(under, over) : value.DeepClone();
        }

        return merged;
    }

    private static string Text(JsonNode? owner, string key) => owner?[key]?.ToString() ?? string.Empty;

    private static bool Flag(JsonObject owner, string key) => owner[key] is JsonValue value && value.TryGetValue<bool>(out var flag) && flag;

    private static string Sanitize(string value)
    {
        var builder = new StringBuilder(value.Length);
        var gap = false;
        foreach (var c in value)
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                builder.Append(char.ToUpperInvariant(c));
                gap = false;
            }
            else if (!gap)
            {
                builder.Append('_');
                gap = true;
            }
        }

        return builder.ToString();
    }
}
