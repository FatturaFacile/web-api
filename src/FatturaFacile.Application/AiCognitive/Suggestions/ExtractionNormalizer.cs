// <copyright file="ExtractionNormalizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Turns the answer of the model into the payload of a draft (Laravel "ExtractionNormalizer"): only the fields of the kind survive,
/// numbers become numbers, scores are clamped to 0.00-1.00 and the contact is linked when the matcher is sure. The model's own
/// overall confidence is capped by the weakest critical field, so one doubtful field is enough to send the item to a person.
/// </summary>
/// <param name="contacts">The contact matcher.</param>
public sealed class ExtractionNormalizer(ContactMatcher contacts)
{
    private const int MaxLines = 100;

    private static readonly string[] PartyFields = ["company_name", "email", "vat_number"];

    private static readonly string[] TicketPriorities = ["low", "medium", "high", "critical"];

    /// <summary>Normalizes an answer.</summary>
    /// <param name="kind">The kind of draft.</param>
    /// <param name="raw">The answer of the model.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft with its scores.</returns>
    public Task<NormalizedExtraction> NormalizeAsync(string kind, JsonObject raw, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(raw);
        return NormalizeCoreAsync(kind, raw, cancellationToken);
    }

    private static Dictionary<string, decimal> Confidences(JsonNode? raw)
    {
        var scores = new Dictionary<string, decimal>(StringComparer.Ordinal);
        if (raw is not JsonObject fields)
        {
            return scores;
        }

        foreach (var (field, value) in fields)
        {
            if (Number(value) is not null)
            {
                scores[field] = Score(value);
            }
        }

        return scores;
    }

    private static decimal Score(JsonNode? value) =>
        Number(value) is { } number ? Math.Round(Math.Max(0m, Math.Min(1m, number)), 2, MidpointRounding.AwayFromZero) : 0m;

    private static decimal? Number(JsonNode? node) => node is JsonValue value ? NumberOf(value) : null;

    private static decimal? NumberOf(JsonValue value) => value.TryGetValue<decimal>(out var number) ? number : ParseNumber(value);

    private static decimal? ParseNumber(JsonValue value) =>
        value.TryGetValue<string>(out var text) && AiText.TryNumber(text, out var parsed) ? parsed : null;

    private static string? Text(JsonNode? node, int max) => node is JsonValue value ? TextOf(value, max) : null;

    private static string? TextOf(JsonValue value, int max) => value.TryGetValue<string>(out var text) ? AiText.Clean(text, max) : NonString(value, max);

    private static string? NonString(JsonValue value, int max) =>
        value.GetValueKind() is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False ? AiText.Clean(value.ToJsonString(), max) : null;

    private static string? Currency(JsonNode? node)
    {
        var code = Text(node, 3)?.ToUpperInvariant();
        return code is { Length: 3 } && code.All(char.IsAsciiLetterUpper) ? code : null;
    }

    private static string? Date(JsonNode? node)
    {
        if (node is not JsonValue value || !value.TryGetValue<string>(out var text) || text.Length != 10)
        {
            return null;
        }

        for (var index = 0; index < text.Length; index++)
        {
            var valid = index is 4 or 7 ? text[index] == '-' : char.IsAsciiDigit(text[index]);
            if (!valid)
            {
                return null;
            }
        }

        return text;
    }

    private static JsonObject Party(JsonNode? node)
    {
        var raw = node as JsonObject;
        var block = new JsonObject();
        foreach (var field in PartyFields)
        {
            block[field] = Text(raw?[field], 255);
        }

        return block;
    }

    private static string? Member(JsonObject block, string field) =>
        block[field] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static JsonArray Lines(JsonNode? raw, string quantityKey)
    {
        var lines = new JsonArray();
        if (raw is not JsonArray items)
        {
            return lines;
        }

        foreach (var item in items.OfType<JsonObject>().Take(MaxLines))
        {
            lines.Add(new JsonObject
            {
                ["description"] = Text(item["description"], 255),
                [quantityKey] = Number(item[quantityKey] ?? item["quantity"]),
                ["unit_price"] = Number(item["unit_price"]),
                ["tax_rate"] = Number(item["tax_rate"]),
                ["uom"] = Text(item["uom"], 20),
            });
        }

        return lines;
    }

    private static decimal? Total(JsonArray lines)
    {
        decimal total = 0;
        var known = false;
        foreach (var line in lines.OfType<JsonObject>())
        {
            if (Number(line["quantity"] ?? line["quantity_ordered"]) is { } quantity && Number(line["unit_price"]) is { } price)
            {
                total += quantity * price;
                known = true;
            }
        }

        return known ? Math.Round(total, 2, MidpointRounding.AwayFromZero) : null;
    }

    private static JsonObject Contact(JsonObject raw)
    {
        var type = Text(raw["type"], 20)?.ToLowerInvariant();
        var country = Text(raw["country"], 10)?.ToUpperInvariant();
        return new JsonObject
        {
            ["type"] = string.Equals(type, "supplier", StringComparison.Ordinal) ? "supplier" : "customer",
            ["company_name"] = Text(raw["company_name"], 255),
            ["first_name"] = Text(raw["first_name"], 100),
            ["last_name"] = Text(raw["last_name"], 100),
            ["email"] = Text(raw["email"], 255),
            ["phone"] = Text(raw["phone"], 40),
            ["vat_number"] = Text(raw["vat_number"], 40),
            ["country"] = country is { Length: 2 } && country.All(char.IsAsciiLetterUpper) ? country : null,
        };
    }

    private async Task<JsonObject> QuoteAsync(JsonObject raw, Dictionary<string, decimal> confidences, CancellationToken cancellationToken)
    {
        var customer = Party(raw["customer"]);
        var match = await contacts.FindAsync(Member(customer, "email"), Member(customer, "vat_number"), Member(customer, "company_name"), cancellationToken).ConfigureAwait(false);
        confidences["customer"] = Math.Min(confidences.GetValueOrDefault("customer", 1m), match?.Confidence ?? 0.5m);
        return new JsonObject
        {
            ["contact_id"] = match?.Id.ToString("D"),
            ["customer"] = customer,
            ["currency"] = Currency(raw["currency"]),
            ["valid_until"] = Date(raw["valid_until"]),
            ["notes"] = Text(raw["notes"], 2000),
            ["items"] = Lines(raw["items"], "quantity"),
        };
    }

    private async Task<JsonObject> OrderAsync(JsonObject raw, Dictionary<string, decimal> confidences, CancellationToken cancellationToken)
    {
        var supplier = Party(raw["supplier"]);
        var match = await contacts.FindAsync(Member(supplier, "email"), Member(supplier, "vat_number"), Member(supplier, "company_name"), cancellationToken).ConfigureAwait(false);
        confidences["supplier"] = Math.Min(confidences.GetValueOrDefault("supplier", 1m), match?.Confidence ?? 0.5m);
        return new JsonObject
        {
            ["supplier_id"] = match?.Id.ToString("D"),
            ["supplier"] = supplier,
            ["currency"] = Currency(raw["currency"]),
            ["order_date"] = Date(raw["order_date"]),
            ["expected_delivery_date"] = Date(raw["expected_delivery_date"]),
            ["notes"] = Text(raw["notes"], 2000),
            ["lines"] = Lines(raw["lines"], "quantity_ordered"),
        };
    }

    private async Task<JsonObject> TicketAsync(JsonObject raw, CancellationToken cancellationToken)
    {
        var email = Text(raw["contact_email"], 255);
        var match = await contacts.FindAsync(email, vatNumber: null, Text(raw["customer_name"], 255), cancellationToken).ConfigureAwait(false);
        var priority = (Text(raw["priority"], 20) ?? "medium").ToLowerInvariant();
        return new JsonObject
        {
            ["title"] = Text(raw["title"], 120),
            ["description"] = Text(raw["description"], 10000),
            ["priority"] = TicketPriorities.Contains(priority, StringComparer.Ordinal) ? priority : "medium",
            ["customer_id"] = match?.Id.ToString("D"),
            ["contact_email"] = email,
            ["contact_phone"] = Text(raw["contact_phone"], 40),
        };
    }

    private async Task<NormalizedExtraction> NormalizeCoreAsync(string kind, JsonObject raw, CancellationToken cancellationToken)
    {
        var confidences = Confidences(raw["field_confidences"]);
#pragma warning disable IDE0028 // JsonObject is not a collection expression target.
        var payload = kind switch
        {
            SuggestionKinds.SalesQuote => await QuoteAsync(raw, confidences, cancellationToken).ConfigureAwait(false),
            SuggestionKinds.PurchaseOrder => await OrderAsync(raw, confidences, cancellationToken).ConfigureAwait(false),
            SuggestionKinds.SupportTicket => await TicketAsync(raw, cancellationToken).ConfigureAwait(false),
            SuggestionKinds.Contact => Contact(raw),
            _ => new JsonObject(),
        };
#pragma warning restore IDE0028
        var overall = Score(raw["overall_confidence"]);
        if (confidences.Count > 0)
        {
            overall = Math.Min(overall, confidences.Values.Min());
        }

        var lines = payload["items"] as JsonArray ?? payload["lines"] as JsonArray;
        var reasoning = raw["reasoning"] is JsonValue value && value.TryGetValue<string>(out var text) ? AiText.Truncate(text, 1000) : null;
        var scores = new JsonObject();
        foreach (var (field, score) in confidences)
        {
            scores[field] = score;
        }

        return new NormalizedExtraction(payload, scores, Math.Round(overall, 2, MidpointRounding.AwayFromZero), lines is null ? null : Total(lines), reasoning);
    }
}
