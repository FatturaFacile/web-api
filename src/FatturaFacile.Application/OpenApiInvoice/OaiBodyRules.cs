// <copyright file="OaiBodyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Checks the members of a configuration payload, reporting failures by their dotted path.</summary>
/// <param name="fail">The failure sink: path and message.</param>
public sealed class OaiBodyRules(Action<string, string> fail)
{
    private const int MaxStores = 50;
    private const int MaxRows = 1000;

    /// <summary>Requires a JSON boolean when the member is present.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    public void Boolean(JsonObject source, string name)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is { } node && node.GetValueKind() is not (JsonValueKind.True or JsonValueKind.False))
        {
            fail(name, $"The {name} field must be true or false.");
        }
    }

    /// <summary>Checks a text member.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="max">The longest value.</param>
    /// <param name="required">Whether it must be present.</param>
    public void Text(JsonObject source, string name, string path, int max, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        var node = source[name];
        if (node is null)
        {
            if (required)
            {
                fail(path, $"The {path} field is required.");
            }

            return;
        }

        if (node.GetValueKind() != JsonValueKind.String)
        {
            fail(path, $"The {path} field must be a string.");
            return;
        }

        var value = node.GetValue<string>();
        if (required && string.IsNullOrWhiteSpace(value))
        {
            fail(path, $"The {path} field is required.");
        }
        else if (value.Length > max)
        {
            fail(path, $"The {path} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>Checks the postal addresses.</summary>
    /// <param name="source">The payload.</param>
    /// <param name="country">The country.</param>
    /// <param name="creating">Whether the company is being registered.</param>
    public void Addresses(JsonObject source, string country, bool creating)
    {
        ArgumentNullException.ThrowIfNull(source);
        var italy = string.Equals(country, OaiCountries.Italy, StringComparison.Ordinal);
        var name = italy ? "merchant_address" : "address";
        if (source[name] is null)
        {
            if (creating && !italy)
            {
                fail(name, $"The {name} field is required.");
            }

            return;
        }

        if (source[name] is not JsonObject address)
        {
            fail(name, $"The {name} field must be an object.");
            return;
        }

        Text(address, "street_address", name + ".street_address", 255, required: true);
        Text(address, "zip_code", name + ".zip_code", italy ? 10 : 12, required: true);
        Text(address, "city", name + ".city", 120, required: true);
        if (italy)
        {
            Text(address, "street_number", name + ".street_number", 20, required: true);
            Text(address, "province", name + ".province", 2, required: true);
        }
    }

    /// <summary>Checks the Italian stores and receipt authentication.</summary>
    /// <param name="source">The payload.</param>
    /// <param name="creating">Whether the company is being registered.</param>
    public void Italian(JsonObject source, bool creating)
    {
        ArgumentNullException.ThrowIfNull(source);
        Boolean(source, "receipts");
        Boolean(source, "e_receipts");
        Boolean(source, "legal_storage");
        foreach (var (store, index) in Objects(source, "stores", "stores", MaxStores))
        {
            var path = "stores." + index.ToString(CultureInfo.InvariantCulture);
            Text(store, "label", path + ".label", 120, required: true);
            foreach (var (register, position) in Objects(store, "cash_registers", path + ".cash_registers", MaxStores))
            {
                Text(register, "label", path + ".cash_registers." + position.ToString(CultureInfo.InvariantCulture) + ".label", 120, required: true);
            }
        }

        if (source["receipts_authentication"] is { } node)
        {
            if (node is not JsonObject authentication)
            {
                fail("receipts_authentication", "The receipts_authentication field must be an object.");
                return;
            }

            Text(authentication, "taxCode", "receipts_authentication.taxCode", 16, required: true);
            Text(authentication, "password", "receipts_authentication.password", 255, creating);
            Text(authentication, "pin", "receipts_authentication.pin", 20, creating);
        }
    }

    /// <summary>Checks the callback bindings sent by the caller.</summary>
    /// <param name="source">The payload.</param>
    /// <param name="country">The country.</param>
    public void Callbacks(JsonObject source, string country)
    {
        ArgumentNullException.ThrowIfNull(source);
        var events = OaiCountries.CallbackEvents(country);
        foreach (var (binding, index) in Objects(source, "api_configurations", "api_configurations", MaxStores))
        {
            var path = "api_configurations." + index.ToString(CultureInfo.InvariantCulture);
            if (!events.Contains(OaiText.Read(binding, "event"), StringComparer.Ordinal))
            {
                fail(path + ".event", "The selected event is invalid.");
            }

            if (binding["callback"] is not JsonObject callback)
            {
                fail(path + ".callback", "The callback field is required.");
                continue;
            }

            if (!Uri.TryCreate(OaiText.Read(callback, "url"), UriKind.Absolute, out var url) || !string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
            {
                fail(path + ".callback.url", "The callback url must be a valid https URL.");
            }

            if (callback["method"] is not null && OaiText.Read(callback, "method") is not ("POST" or "JSON"))
            {
                fail(path + ".callback.method", "The selected callback method is invalid.");
            }

            if (callback["retry"] is { } retry && !(retry is JsonValue number && number.TryGetValue<int>(out var times) && times is >= 0 and <= 10))
            {
                fail(path + ".callback.retry", "The callback retry must be between 0 and 10.");
            }
        }
    }

    /// <summary>Checks a member against the accepted values.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="accepted">The accepted values.</param>
    /// <param name="required">Whether it must be present.</param>
    public void OneOf(JsonObject source, string name, string path, IReadOnlyCollection<string> accepted, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(accepted);
        if (source[name] is null)
        {
            Missing(path, required);
        }
        else if (!accepted.Contains(OaiText.Read(source, name), StringComparer.Ordinal))
        {
            fail(path, $"The selected {path} is invalid.");
        }
    }

    /// <summary>Checks a date or date and time.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="required">Whether it must be present.</param>
    /// <returns>The instant, when it is valid.</returns>
    public DateTimeOffset? Date(JsonObject source, string name, string path, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required);
            return null;
        }

        if (DateTimeOffset.TryParse(OaiText.Read(source, name), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date))
        {
            return date;
        }

        fail(path, $"The {path} field must be a valid date.");
        return null;
    }

    /// <summary>Checks a day written as year, month and day.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="required">Whether it must be present.</param>
    public void Day(JsonObject source, string name, string path, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required);
        }
        else if (!DateOnly.TryParseExact(OaiText.Read(source, name), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            fail(path, $"The {path} field must match the format Y-m-d.");
        }
    }

    /// <summary>Requires a number.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    public void Number(JsonObject source, string name, string path)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required: true);
        }
        else if (!decimal.TryParse(OaiText.Read(source, name), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            fail(path, $"The {path} field must be a number.");
        }
    }

    /// <summary>Checks a whole number that is not negative.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="required">Whether it must be present.</param>
    public void Count(JsonObject source, string name, string path, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required);
        }
        else if (!int.TryParse(OaiText.Read(source, name), NumberStyles.None, CultureInfo.InvariantCulture, out _))
        {
            fail(path, $"The {path} field must be an integer of at least 0.");
        }
    }

    /// <summary>Gets a member that must be an object when present.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <returns>The object, or <see langword="null"/>.</returns>
    public JsonObject? Section(JsonObject source, string name, string path)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is { } node && node is not JsonObject)
        {
            fail(path, $"The {path} field must be an object.");
        }

        return source[name] as JsonObject;
    }

    /// <summary>Gets the objects of a list with their dotted paths.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="required">Whether at least one object must be there.</param>
    /// <returns>The objects.</returns>
    public IReadOnlyList<(JsonObject Item, string Path)> Rows(JsonObject source, string name, string path, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        var found = Objects(source, name, path, MaxRows);
        if (required && found.Count == 0 && source[name] is null or JsonArray { Count: 0 })
        {
            Missing(path, required: true);
        }

        return [.. found.Select(f => (f.Item, path + "." + f.Index.ToString(CultureInfo.InvariantCulture)))];
    }

    private void Missing(string path, bool required)
    {
        if (required)
        {
            fail(path, $"The {path} field is required.");
        }
    }

    private List<(JsonObject Item, int Index)> Objects(JsonObject source, string name, string path, int max)
    {
        var node = source[name];
        if (node is null)
        {
            return [];
        }

        if (node is not JsonArray list || list.Count > max || list.Any(i => i is not JsonObject))
        {
            fail(path, $"The {path} field must be a list of at most {max.ToString(CultureInfo.InvariantCulture)} objects.");
            return [];
        }

        return [.. list.OfType<JsonObject>().Select((item, index) => (item, index))];
    }
}
