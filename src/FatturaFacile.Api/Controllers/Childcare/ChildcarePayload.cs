// <copyright file="ChildcarePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Childcare;

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>Reads the body of a child, so that an absent field differs from a null one.</summary>
public static class ChildcarePayload
{
    /// <summary>Reads the values of a child.</summary>
    /// <param name="reader">The field reader that collects the type errors.</param>
    /// <param name="body">The body.</param>
    /// <returns>The values.</returns>
    public static ChildcareChildFields ReadChild(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ChildcareChildFields(
            reader.ReadGuid(body, "group_id"),
            reader.ReadGuid(body, "billing_contact_id"),
            reader.ReadString(body, "first_name"),
            reader.ReadString(body, "last_name"),
            reader.ReadDateOnly(body, "birth_date"),
            reader.ReadString(body, "allergies"),
            reader.ReadString(body, "dietary_notes"),
            reader.ReadString(body, "health_notes"),
            reader.ReadString(body, "subsidy_canton"),
            reader.ReadDecimalMap(body, "subsidy_inputs"),
            reader.ReadDateOnly(body, "enrolled_on"),
            reader.ReadDateOnly(body, "left_on"),
            reader.ReadString(body, "status"));
    }
}
