// <copyright file="InvalidModelStateResponseFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Errors;

/// <summary>
/// Turns MVC model binding failures into the same 422 problem response as the validation pipeline behavior.
/// </summary>
public static class InvalidModelStateResponseFactory
{
    /// <summary>
    /// Creates the 422 response of an invalid model state.
    /// </summary>
    /// <param name="context">The action context.</param>
    /// <returns>The result.</returns>
    public static IActionResult Create(ActionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        // Different model state keys can name the same field: a body that cannot be read reports "$" and, for a
        // parameter called "body", "body" too.
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .GroupBy(entry => NormalizeKey(entry.Key), StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<string>)[.. group.SelectMany(entry => entry.Value!.Errors).Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "The value is not valid." : e.ErrorMessage)],
                StringComparer.Ordinal);

        var problem = new ProblemDescriptor(StatusCodes.Status422UnprocessableEntity, RequestValidationException.ValidationFailed, "The given data was invalid.")
        {
            Errors = errors,
        };
        var details = ProblemResponseWriter.Build(context.HttpContext, problem, "Unprocessable Entity", problem.Message);
        return new ObjectResult(details)
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity,
            ContentTypes = { "application/problem+json" },
        };
    }

    /// <summary>
    /// Normalizes a model state key: "$.legalName" or "LegalName" become "legal_name"; an empty key becomes "body".
    /// </summary>
    /// <param name="key">The model state key.</param>
    /// <returns>The snake_case field name.</returns>
    public static string NormalizeKey(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var trimmed = key.TrimStart('$', '.');
        return trimmed.Length == 0 ? "body" : FieldNames.ToSnakeCase(trimmed);
    }
}
