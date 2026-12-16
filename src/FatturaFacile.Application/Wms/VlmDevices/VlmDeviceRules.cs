// <copyright file="VlmDeviceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// The field rules of a vertical lift module (the Laravel "VlmDeviceRequest"). A registration requires the warehouse, the code, the
/// name and the maker; a change only validates the fields it sends.
/// </summary>
public static class VlmDeviceRules
{
    private const int PathMaxLength = 200;
    private const int OperationMaxLength = 40;

    private static readonly string[] PathKeys = ["dispatch_path", "status_path", "cancel_path", "ping_path"];

    private static readonly string[] StatusWords = [WmsVlmRequestStatuses.Dispatched, WmsVlmRequestStatuses.InProgress, WmsVlmRequestStatuses.Completed, WmsVlmRequestStatuses.Failed, WmsVlmRequestStatuses.Cancelled];

    /// <summary>Checks the fields shared by the registration and the change.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the lift is registered (the code, the name and the maker are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, IVlmDeviceBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, VlmDevice.CodeMaxLength);
        ContractRules.Text(failures, "name", body.Name, presence, VlmDevice.NameMaxLength);
        ContractRules.OneOf(failures, "vendor", body.Vendor, presence, WmsVlmVendors.All);
        CheckEndpoint(failures, body.EndpointUrl);
        ContractRules.Text(failures, "auth_token", body.AuthToken, Presence.Optional, VlmDevice.AuthTokenMaxLength);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, VlmDevice.NotesMaxLength);
        CheckSettings(failures, body.Settings);
    }

    /// <summary>Checks the gateway overrides of a lift.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="settings">The settings, a JSON object.</param>
    public static void CheckSettings(ICollection<ValidationFailure> failures, Optional<JsonElement?> settings)
    {
        if (WmsJsonRules.ObjectOf(failures, "settings", settings) is not { } owner)
        {
            return;
        }

        foreach (var key in PathKeys)
        {
            WmsJsonRules.Text(failures, "settings", owner, key, PathMaxLength);
        }

        if (MapOf(failures, owner, "operations") is { } operations)
        {
            using var properties = operations.EnumerateObject();
            foreach (var property in properties)
            {
                WmsJsonRules.Text(failures, "settings.operations", operations, property.Name, OperationMaxLength);
            }
        }

        if (MapOf(failures, owner, "statuses") is { } statuses)
        {
            using var properties = statuses.EnumerateObject();
            foreach (var property in properties)
            {
                WmsJsonRules.OneOf(failures, "settings.statuses", statuses, property.Name, StatusWords);
            }
        }
    }

    private static void CheckEndpoint(ICollection<ValidationFailure> failures, Optional<string?> endpoint)
    {
        ContractRules.Text(failures, "endpoint_url", endpoint, Presence.Optional, VlmDevice.EndpointMaxLength);
        if (endpoint.Value is { Length: > 0 and <= VlmDevice.EndpointMaxLength } text && !IsHttpUrl(text))
        {
            ContractRules.Add(failures, "endpoint_url", "The endpoint url field must be a valid URL.");
        }
    }

    private static bool IsHttpUrl(string text) =>
        Uri.TryCreate(text, UriKind.Absolute, out var uri) && (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal));

    private static JsonElement? MapOf(ICollection<ValidationFailure> failures, JsonElement owner, string key)
    {
        if (!WmsJsonRules.TryGet(owner, key, out var map))
        {
            return null;
        }

        if (map.ValueKind == JsonValueKind.Object)
        {
            return map;
        }

        if (map.ValueKind != JsonValueKind.Array || map.GetArrayLength() > 0)
        {
            ContractRules.Add(failures, "settings." + key, $"The settings.{key} field must be an array.");
        }

        return null;
    }
}
