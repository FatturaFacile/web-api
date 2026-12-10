// <copyright file="CarrierCredentialRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The rules of the credentials of a carrier (the legacy "ValidatesCarrierCredentials"), derived from what the driver declares it
/// reads: any other key is refused, so that a tenant cannot smuggle settings (such as a proxy) into a driver, and every URL must
/// be a public https address.
/// </summary>
public static partial class CarrierCredentialRules
{
    private const int TextMaxLength = 255;
    private const int ServiceCodeMaxLength = 50;
    private const string NotAnArray = "The credentials field must be an array.";

    [GeneratedRegex("^[A-Za-z0-9_-]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AlphaDash { get; }

    /// <summary>
    /// Checks the credentials of a request for a driver.
    /// </summary>
    /// <param name="driver">The driver code (unknown drivers accept any array).</param>
    /// <param name="credentials">The credentials of the request, when it sent them.</param>
    /// <param name="hosts">The check of the hosts the server may call.</param>
    /// <param name="fail">Reports a failure: the field and the message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the credentials were checked.</returns>
    public static Task CheckAsync(string? driver, JsonElement? credentials, IOutboundHostChecker hosts, Action<string, string> fail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(hosts);
        ArgumentNullException.ThrowIfNull(fail);
        return CheckCoreAsync(driver, credentials, hosts, fail, cancellationToken);
    }

    private static async Task CheckCoreAsync(string? driver, JsonElement? credentials, IOutboundHostChecker hosts, Action<string, string> fail, CancellationToken cancellationToken)
    {
        if (credentials is not { ValueKind: not JsonValueKind.Null } element)
        {
            return;
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            fail("credentials", NotAnArray);
            return;
        }

        var keys = CarrierDrivers.CredentialKeys(driver);
        if (keys is null)
        {
            return;
        }

        if (HasUnexpectedKey(element, keys))
        {
            fail("credentials", NotAnArray);
            return;
        }

        var definition = CarrierDrivers.Find(driver)!;
        foreach (var field in definition.Fields)
        {
            if (element.TryGetProperty(field.Key, out var value))
            {
                await CheckFieldAsync(field, value, hosts, fail, cancellationToken).ConfigureAwait(false);
            }
        }

        if (definition.Sender && element.TryGetProperty(CarrierDrivers.SenderKey, out var sender))
        {
            CheckSender(sender, fail);
        }
    }

    private static bool HasUnexpectedKey(JsonElement element, IReadOnlyList<string> allowed)
    {
        using var properties = element.EnumerateObject();
        foreach (var property in properties)
        {
            if (!allowed.Contains(property.Name, StringComparer.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static async Task CheckFieldAsync(CarrierDriverField field, JsonElement value, IOutboundHostChecker hosts, Action<string, string> fail, CancellationToken cancellationToken)
    {
        var name = "credentials." + field.Key;
        if (value.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            fail(name, $"The {Label(name)} field must be a string.");
            return;
        }

        var text = value.GetString()!;
        var max = string.Equals(field.Key, "service_code", StringComparison.Ordinal) ? ServiceCodeMaxLength : TextMaxLength;
        if (text.Length > max)
        {
            fail(name, $"The {Label(name)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (text.Length > 0)
        {
            await CheckTextAsync(field, name, text, hosts, fail, cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task CheckTextAsync(CarrierDriverField field, string name, string text, IOutboundHostChecker hosts, Action<string, string> fail, CancellationToken cancellationToken)
    {
        if (string.Equals(field.Key, "base_url", StringComparison.Ordinal))
        {
            if (!await IsPublicHttpsAsync(text, hosts, cancellationToken).ConfigureAwait(false))
            {
                fail(name, "The carrier base URL must be a public https address.");
            }
        }
        else if (string.Equals(field.Key, "service_code", StringComparison.Ordinal))
        {
            if (!AlphaDash.IsMatch(text))
            {
                fail(name, $"The {Label(name)} field must only contain letters, numbers, dashes, and underscores.");
            }
        }
        else if (field.Options is { } options && !options.Contains(text, StringComparer.Ordinal))
        {
            fail(name, $"The selected {Label(name)} is invalid.");
        }
    }

    private static void CheckSender(JsonElement sender, Action<string, string> fail)
    {
        if (sender.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        if (sender.ValueKind != JsonValueKind.Object || HasUnexpectedKey(sender, CarrierDrivers.SenderKeys))
        {
            fail("credentials.sender", "The credentials.sender field must be an array.");
            return;
        }

        using var properties = sender.EnumerateObject();
        foreach (var property in properties)
        {
            var name = "credentials.sender." + property.Name;
            if (property.Value.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            if (property.Value.ValueKind != JsonValueKind.String)
            {
                fail(name, $"The {Label(name)} field must be a string.");
            }
            else if (property.Value.GetString()!.Length > TextMaxLength)
            {
                fail(name, $"The {Label(name)} field must not be greater than {TextMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }

    private static async Task<bool> IsPublicHttpsAsync(string url, IOutboundHostChecker hosts, CancellationToken cancellationToken)
    {
        var plain = !url.Any(ch => char.IsControl(ch) || char.IsWhiteSpace(ch) || ch == '\\');
        if (!plain || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return false;
        }

        var allowed = string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) && uri.Host.Length > 0 && uri.UserInfo.Length == 0;
        return allowed && await hosts.IsPublicHostAsync(uri.IdnHost, cancellationToken).ConfigureAwait(false);
    }

    private static string Label(string name) => name.Replace('_', ' ');
}
