// <copyright file="DropshipRecipientResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Determines the final recipient of a dropshipment: the address of the request with the customer name as default, the country
/// in upper case and the mandatory parts checked (Laravel "DropshipmentService::recipient").
/// </summary>
public static class DropshipRecipientResolver
{
    /// <summary>
    /// Builds the recipient address.
    /// </summary>
    /// <param name="requested">The address of the request.</param>
    /// <param name="customer">The customer of the sales order, or <see langword="null"/>.</param>
    /// <returns>The address by field name: name, street, postal_code, city and country_code are always present.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A mandatory part of the address is missing (422).</exception>
    public static IReadOnlyDictionary<string, string> Resolve(DropshipAddressInput requested, Contact? customer)
    {
        ArgumentNullException.ThrowIfNull(requested);
        var name = ProcurementInputs.Text(requested.Name) ?? customer?.DisplayName;
        RequirePart(name, "name");
        RequirePart(requested.Street, "street");
        RequirePart(requested.PostalCode, "postal_code");
        RequirePart(requested.City, "city");
        RequirePart(requested.CountryCode, "country_code");
        var map = new Dictionary<string, string>(StringComparer.Ordinal) { ["name"] = name!.Trim() };
        Put(map, "street", requested.Street);
        Put(map, "house_number", requested.HouseNumber);
        Put(map, "postal_code", requested.PostalCode);
        Put(map, "city", requested.City);
        Put(map, "region", requested.Region);
        map["country_code"] = requested.CountryCode!.Trim().ToUpperInvariant();
        Put(map, "phone", requested.Phone);
        Put(map, "email", requested.Email);
        Put(map, "delivery_notes", requested.DeliveryNotes);
        return map;
    }

    private static void Put(Dictionary<string, string> map, string key, string? value)
    {
        if (ProcurementInputs.Text(value) is { } text)
        {
            map[key] = text;
        }
    }

    private static void RequirePart(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw ProcurementErrors.RuleViolation("delivery_address." + field, $"The delivery address needs a {field}.");
        }
    }
}
