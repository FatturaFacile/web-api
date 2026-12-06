// <copyright file="ScimErrorsAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FatturaFacile.Api.Scim;

/// <summary>
/// Turns the exceptions of the SCIM handlers into SCIM error documents (RFC 7644 section 3.12) instead of problem
/// documents.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class ScimErrorsAttribute : ExceptionFilterAttribute
{
    /// <inheritdoc/>
    public override void OnException(ExceptionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var (status, detail, type) = context.Exception switch
        {
            EntityNotFoundException => (StatusCodes.Status404NotFound, "The resource does not exist.", null),
            ConflictException conflict => (StatusCodes.Status409Conflict, conflict.Message, "uniqueness"),
            ForbiddenAccessException forbidden => (StatusCodes.Status403Forbidden, forbidden.Message, null),
            RequestValidationException validation => (StatusCodes.Status400BadRequest, string.Join(' ', validation.Errors.SelectMany(e => e.Value)), "invalidValue"),
            BadRequestException bad => (StatusCodes.Status400BadRequest, bad.Message, string.Equals(bad.Code, ScimFilter.InvalidCode, StringComparison.Ordinal) ? "invalidFilter" : "invalidValue"),
            _ => (0, string.Empty, null),
        };
        if (status == 0)
        {
            return;
        }

        context.Result = new ContentResult
        {
            StatusCode = status,
            ContentType = ScimWire.ContentType,
            Content = JsonSerializer.Serialize(ScimWire.Error(status, detail, type)),
        };
        context.ExceptionHandled = true;
    }
}
