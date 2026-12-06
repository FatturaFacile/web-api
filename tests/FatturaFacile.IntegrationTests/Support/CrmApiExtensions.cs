// <copyright file="CrmApiExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

public static class CrmApiExtensions
{
    public const string Contacts = CrmTestSupport.Root + "/contacts";

    public static Task<JsonElement> CreateContactAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(Contacts, body);
    }

    public static async Task<JsonElement> DataAsync(this HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        return body.GetProperty("data").Clone();
    }

    public static string? Text(this JsonElement element, string property)
    {
        var value = element.GetProperty(property);
        return value.ValueKind == JsonValueKind.Null ? null : value.GetString();
    }

    public static string Code(this JsonElement problem) => problem.GetProperty("code").GetString()!;

    public static string[] Names(this JsonElement body) => body.Strings("company_name");

    public static async Task<string> CreateAddressAsync(this HttpClient client, Guid contactId, string type = "billing", bool? isDefault = null)
    {
        var body = isDefault is null
            ? (object)new { type, street = "Via Roma", postal_code = "6900", city = "Lugano", country = "CH" }
            : new { type, street = "Via Roma", postal_code = "6900", city = "Lugano", country = "CH", is_default = isDefault };
        var created = await client.CreateAsync($"{CrmApiExtensions.Contacts}/{contactId}/addresses", body);
        return created.Id();
    }

    public static async Task<string> CreatePersonAsync(this HttpClient client, Guid contactId, string lastName, bool? isPrimary = null)
    {
        var body = isPrimary is null
            ? (object)new { last_name = lastName }
            : new { last_name = lastName, is_primary = isPrimary };
        var created = await client.CreateAsync($"{CrmApiExtensions.Contacts}/{contactId}/persons", body);
        return created.Id();
    }
}
