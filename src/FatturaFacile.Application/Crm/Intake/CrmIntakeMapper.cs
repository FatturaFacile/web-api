// <copyright file="CrmIntakeMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>
/// Maps the deliveries of forms and advertising platforms to leads: the configured mapping wins, then the usual
/// English and Italian names; other scalar values are kept as custom fields.
/// </summary>
public static class CrmIntakeMapper
{
    private static readonly Dictionary<string, string> Aliases = BuildAliases();

    private static readonly HashSet<string> Transport =
    [
        with(StringComparer.Ordinal),
        "apikey", "hp", "externalid", "submissionid", "entryid", "id", "leadgenid", "leadid", "event", "secret", "token",
    ];

    private static readonly HashSet<string> Envelopes = [with(StringComparer.Ordinal), "fields", "fielddata", "answers", "formresponse", "lead", "data"];

    private static readonly HashSet<string> NameKeys = [with(StringComparer.Ordinal), "name", "label", "key", "questionid"];

    private static readonly HashSet<string> ValueKeys = [with(StringComparer.Ordinal), "value", "values", "answer"];

    /// <summary>Maps a delivery.</summary>
    /// <param name="fields">The fields of the body.</param>
    /// <param name="fieldMap">The configured mapping from the name of the sender to the name of the lead.</param>
    /// <returns>The lead.</returns>
    public static CrmIntakeLead Map(IReadOnlyDictionary<string, JsonElement> fields, IReadOnlyDictionary<string, string> fieldMap)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(fieldMap);
        var flat = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, value) in fields)
        {
            Flatten(flat, name, value);
        }

        var mapping = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (from, to) in fieldMap)
        {
            mapping[Key(from)] = to;
        }

        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        var custom = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, value) in flat)
        {
            var key = Key(name);
            if (mapping.TryGetValue(key, out var mapped) && Aliases.TryGetValue(Key(mapped), out var target))
            {
                values[target] = value;
            }
            else if (Aliases.TryGetValue(key, out var known))
            {
                _ = values.TryAdd(known, value);
            }
            else if (!Transport.Contains(key) && custom.Count < 50 && name.Length <= 100)
            {
                custom[name] = Cut(value, 1000);
            }
        }

        var lead = Build(values);
        lead.CustomFields = custom.Count == 0 ? null : JsonSerializer.Serialize(custom);
        if (lead.CustomFields is { Length: > 8000 })
        {
            lead.CustomFields = null;
        }

        string? external = null;
        foreach (var name in new[] { "externalid", "submissionid", "entryid" })
        {
            external ??= Find(flat, name);
        }

        // Entry numbers restart with every form (WordPress), so the form is part of the identity of the delivery.
        if (external is not null && Find(flat, "formid") is { } form)
        {
            external = $"{form}:{external}";
        }

        foreach (var name in new[] { "leadgenid", "leadid", "id" })
        {
            external ??= Find(flat, name);
        }

        var type = Find(flat, "event");
        return new CrmIntakeLead(lead, external is { Length: > 191 } ? external[..191] : external, type);
    }

    private static string Key(string name) => new([.. name.Where(char.IsAsciiLetterOrDigit).Select(char.ToLowerInvariant)]);

    private static string? Find(Dictionary<string, string> flat, string key) =>
        flat.FirstOrDefault(p => string.Equals(Key(p.Key), key, StringComparison.Ordinal)).Value;

    private static string Cut(string value, int length) => value.Length <= length ? value : value[..length];

    private static void Add(Dictionary<string, string> flat, string name, JsonElement value)
    {
        if (CrmIntakeBody.Text(value) is { } text)
        {
            _ = flat.TryAdd(name, text);
        }
    }

    /// <summary>Flattens the nested envelopes "fields", "field_data", "answers", "formResponse.answers" and "lead".</summary>
    /// <param name="flat">The flattened values.</param>
    /// <param name="name">The name.</param>
    /// <param name="value">The value.</param>
    private static void Flatten(Dictionary<string, string> flat, string name, JsonElement value)
    {
        if (!Envelopes.Contains(Key(name)))
        {
            Add(flat, name, value);
            return;
        }

        if (value.ValueKind == JsonValueKind.Object)
        {
            using var properties = value.EnumerateObject();
            foreach (var property in properties)
            {
                Flatten(flat, property.Name, property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            using var items = value.EnumerateArray();
            foreach (var item in items)
            {
                if (item.ValueKind == JsonValueKind.Object)
                {
                    Answer(flat, item);
                }
            }
        }
    }

    private static void Answer(Dictionary<string, string> flat, JsonElement item)
    {
        string? key = null;
        JsonElement? answer = null;
        using var properties = item.EnumerateObject();
        foreach (var property in properties)
        {
            var inner = Key(property.Name);
            if (NameKeys.Contains(inner))
            {
                key ??= CrmIntakeBody.Text(property.Value);
            }
            else if (ValueKeys.Contains(inner))
            {
                answer = property.Value;
            }
        }

        if (key is not null && answer is { } found)
        {
            Add(flat, key, found);
        }
    }

    private static CrmLead Build(Dictionary<string, string> values)
    {
        var lead = new CrmLead
        {
            FirstName = Get("first_name", 100),
            LastName = Get("last_name", 100),
            CompanyName = Get("company_name", 200),
            Title = Get("title", 100),
            Email = Get("email", 254),
            Phone = Get("phone", 40),
            Website = Get("website", 255),
            Country = Get("country", 2)?.ToUpperInvariant() ?? string.Empty,
            VatNumber = Get("vat_number", 30),
            Industry = Get("industry", 100),
            Region = Get("state_region", 100),
            ProductLine = Get("product_line", 100),
            CompanySize = Whole(Get("employee_count", 50)),
            EstimatedRevenue = Number(Get("annual_revenue_estimate", 50)),
            EstimatedBudget = Number(Get("estimated_budget", 50)),
        };
        if (lead.FirstName is null && lead.LastName is null && Get("full_name", 200) is { } full)
        {
            var parts = full.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            lead.FirstName = parts.Length > 1 ? Cut(parts[0], 100) : null;
            lead.LastName = Cut(parts[^1], 100);
        }

        return lead.Email is { } email && (!email.Contains('@', StringComparison.Ordinal) || email.Contains(' ', StringComparison.Ordinal))
            ? throw new FieldRuleViolationException("crm_webhook_email", "email", "The email address is not valid.")
            : lead;

        string? Get(string name, int length) => values.TryGetValue(name, out var value) ? Cut(value, length) : null;
    }

    private static int? Whole(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var digits = new string([.. value.SkipWhile(c => !char.IsAsciiDigit(c)).TakeWhile(char.IsAsciiDigit)]);
        return int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>Reads an amount: the last separator is the decimal one when one or two digits follow it.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The amount, or null.</returns>
    private static decimal? Number(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var text = new string([.. value.Where(c => char.IsAsciiDigit(c) || c is '.' or ',')]);
        var last = text.LastIndexOfAny(['.', ',']);
        var decimals = last >= 0 && text.Length - last - 1 is 1 or 2;
        var digits = new string([.. text.Where(char.IsAsciiDigit)]);
        var places = decimals ? text.Length - last - 1 : 0;
        return digits.Length is 0 or > 13 ? null : Scaled(digits, places);
    }

    private static decimal Scaled(string digits, int decimalPlaces)
    {
        var number = decimal.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
        var scale = decimalPlaces switch
        {
            1 => 10m,
            2 => 100m,
            _ => 1m,
        };
        return number / scale;
    }

    private static Dictionary<string, string> BuildAliases()
    {
        var names = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["email"] = ["email", "emailaddress", "mail", "workemail", "youremail"],
            ["phone"] = ["phone", "phonenumber", "telephone", "mobile", "telefono", "cellulare", "yourphone", "workphonenumber"],
            ["first_name"] = ["firstname", "nome", "givenname", "yourfirstname"],
            ["last_name"] = ["lastname", "cognome", "surname", "familyname", "yourlastname"],
            ["full_name"] = ["fullname", "name", "yourname", "nomecompleto"],
            ["company_name"] = ["companyname", "company", "azienda", "ragionesociale", "organization", "businessname"],
            ["title"] = ["title", "jobtitle", "role", "ruolo", "position"],
            ["website"] = ["website", "sito", "url", "companywebsite"],
            ["country"] = ["country", "nazione", "paese", "countrycode"],
            ["vat_number"] = ["vatnumber", "vat", "piva", "partitaiva"],
            ["industry"] = ["industry", "settore", "sector"],
            ["employee_count"] = ["employeecount", "employees", "companysize", "dipendenti"],
            ["annual_revenue_estimate"] = ["annualrevenueestimate", "annualrevenue", "revenue", "fatturato", "estimatedrevenue"],
            ["state_region"] = ["stateregion", "state", "region", "provincia", "cantone", "canton"],
            ["product_line"] = ["productline", "product", "prodotto"],
            ["estimated_budget"] = ["estimatedbudget", "budget"],
        };
        var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (target, list) in names)
        {
            foreach (var name in list)
            {
                aliases[name] = target;
            }
        }

        return aliases;
    }
}
