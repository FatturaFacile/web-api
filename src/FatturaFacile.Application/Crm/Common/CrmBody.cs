// <copyright file="CrmBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Crm.Common;

/// <summary>Reads CRM request bodies: snake_case names, trimmed texts, empty texts as null and partial updates.</summary>
public static class CrmBody
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Converters = { new CrmOptionalConverterFactory(), new CrmStringConverter(), new CrmDateOnlyConverter(), new CrmDateTimeConverter() },
    };

    /// <summary>Reads a body as a command.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="body">The request body.</param>
    /// <returns>The command read from the body.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public static T Read<T>(JsonElement body)
        where T : new()
    {
        if (body.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return new T();
        }

        try
        {
            return body.Deserialize<T>(Options) ?? new T();
        }
        catch (JsonException exception)
        {
            var field = string.IsNullOrEmpty(exception.Path) ? "request" : exception.Path.TrimStart('$', '.');
            throw new FieldRuleViolationException("crm_invalid_value", field.Length == 0 ? "request" : field, "The value has an invalid format.");
        }
    }
}
