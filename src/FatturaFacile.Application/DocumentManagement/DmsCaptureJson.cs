// <copyright file="DmsCaptureJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Writes the corrections of a scan as the JSON stored with the version.</summary>
public static class DmsCaptureJson
{
    /// <summary>Writes the corrections.</summary>
    /// <param name="capture">The corrections sent by the device.</param>
    /// <returns>The JSON object, or <see langword="null"/> when the device sent nothing.</returns>
    public static string? Write(DmsCaptureInput? capture)
    {
        if (capture is null)
        {
            return null;
        }

        var json = new JsonObject
        {
            ["rotation"] = capture.Rotation,
            ["deskew_angle"] = capture.DeskewAngle,
            ["auto_enhance"] = capture.AutoEnhance,
            ["client_corrected"] = capture.ClientCorrected,
            ["device"] = capture.Device,
            ["app_version"] = capture.AppVersion,
            ["captured_at"] = capture.CapturedAt?.ToString("O", CultureInfo.InvariantCulture),
        };
        if (capture.Corners is { } corners)
        {
            json["corners"] = new JsonArray([.. corners.Select(c => (JsonNode)new JsonObject { ["x"] = c.X, ["y"] = c.Y })]);
        }

        return json.ToJsonString();
    }
}
