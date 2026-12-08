// <copyright file="SdiReceiptError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// One error of a receipt or of a failed transmission, stored as JSON.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Description">The description.</param>
/// <param name="LineReference">The suggestion SDI gives.</param>
public sealed record SdiReceiptError(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("line_reference")] string? LineReference = null)
{
    /// <summary>
    /// The JSON array kept in the database.
    /// </summary>
    /// <param name="errors">The errors.</param>
    /// <returns>The JSON text.</returns>
    public static string ToJson(IReadOnlyList<SdiReceiptError> errors) => JsonSerializer.Serialize(errors);
}
