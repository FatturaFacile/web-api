// <copyright file="CustomsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the customs HTTP tests.</summary>
public static class CustomsTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/customs";

    /// <summary>Builds the body of an import declaration with one complete line.</summary>
    /// <param name="consignee">The consignee contact.</param>
    /// <returns>The body.</returns>
    public static object ImportBody(Guid consignee) => new
    {
        declaration_type = "import",
        consignee_contact_id = consignee,
        importer_contact_id = consignee,
        dispatch_country = "IT",
        destination_country = "CH",
        clearance_location = 1,
        declaration_time = 1,
        declaration_kind = 1,
        customs_office_number = "CH001251",
        transport_mode = 3,
        transportation_type = 1,
        transportation_country = "IT",
        transportation_number = "AB123CD",
        incoterms = "DAP",
        invoice_currency_type = 1,
        container_numbers = new[] { "MSKU1234567" },
        items = new[] { Line("Steel screws") },
    };

    /// <summary>Builds a complete goods line.</summary>
    /// <param name="description">The description.</param>
    /// <returns>The line.</returns>
    public static object Line(string description) => new
    {
        description,
        commodity_code = "73181500",
        statistical_code = 911,
        gross_mass = 12.5,
        net_mass = 10,
        permit_obligation = 0,
        non_customs_law_obligation = 0,
        customs_clearance_type = 1,
        commercial_good = 1,
        statistical_value = 100.5,
        vat_value = 108,
        vat_code = 1,
        duty_rate = 1.2,
        origin_country = "IT",
        preference = true,
        packaging_type = "CT",
        package_quantity = 2,
        packaging_reference = "BOX",
        produced_documents = new[] { new { document_type = "380", reference = "INV-1", issue_date = "2026-01-15" } },
    };

    /// <summary>Gets the identifier of a presented record.</summary>
    /// <param name="data">The record.</param>
    /// <returns>The identifier.</returns>
    public static Guid Id(JsonElement data) => data.GetProperty("id").GetGuid();
}
