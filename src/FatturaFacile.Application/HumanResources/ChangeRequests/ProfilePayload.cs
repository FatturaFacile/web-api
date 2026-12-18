// <copyright file="ProfilePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Reads the values an employee may propose about their own record; anything else is refused.</summary>
public static class ProfilePayload
{
    private static readonly string[] Keys =
    [
        "first_name", "last_name", "nationality", "marital_status", "dependent_children_count", "tax_residency_country",
        "domicile_address", "domicile_postal_code", "domicile_city", "domicile_municipality_code", "iban", "bic_swift", "bank_name",
    ];

    /// <summary>Reads and checks the proposed values.</summary>
    /// <param name="payload">The sent object.</param>
    /// <param name="failures">The failures found.</param>
    /// <returns>The values.</returns>
    public static ProposedProfile Read(IReadOnlyDictionary<string, JsonElement> payload, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(failures);
        foreach (var (key, value) in payload)
        {
            var expected = string.Equals(key, "dependent_children_count", StringComparison.Ordinal) ? JsonValueKind.Number : JsonValueKind.String;
            if (!Keys.Contains(key, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, $"proposed_payload.{key}", "This field cannot be changed with a request.");
            }
            else if (value.ValueKind != JsonValueKind.Null && (value.ValueKind != expected || (expected == JsonValueKind.Number && !value.TryGetInt32(out _))))
            {
                ContractRules.Add(failures, $"proposed_payload.{key}", "The value has the wrong type.");
            }
        }

        Optional<string?> Text(string key) => payload.TryGetValue(key, out var value) && value.ValueKind is JsonValueKind.String or JsonValueKind.Null ? new Optional<string?>(value.GetString()) : default;
        var proposed = new ProposedProfile
        {
            FirstName = Text("first_name"),
            LastName = Text("last_name"),
            Nationality = Text("nationality"),
            MaritalStatus = Text("marital_status"),
            DependentChildrenCount = payload.TryGetValue("dependent_children_count", out var count) && count.ValueKind == JsonValueKind.Number && count.TryGetInt32(out var children) ? new Optional<int?>(children) : default,
            TaxResidencyCountry = Text("tax_residency_country"),
            DomicileAddress = Text("domicile_address"),
            DomicilePostalCode = Text("domicile_postal_code"),
            DomicileCity = Text("domicile_city"),
            DomicileMunicipalityCode = Text("domicile_municipality_code"),
            Iban = Text("iban"),
            BicSwift = Text("bic_swift"),
            BankName = Text("bank_name"),
        };
        var found = new List<ValidationFailure>();
        DossierValidation.Check(found, proposed, Presence.RequiredWhenSent);
        foreach (var failure in found)
        {
            ContractRules.Add(failures, $"proposed_payload.{failure.PropertyName}", failure.ErrorMessage);
        }

        return proposed;
    }
}
