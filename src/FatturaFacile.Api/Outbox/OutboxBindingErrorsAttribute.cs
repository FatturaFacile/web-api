// <copyright file="OutboxBindingErrorsAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Outbox;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FatturaFacile.Api.Outbox;

/// <summary>
/// Refuses a value that cannot be bound (a malformed identifier or body) with a localized message and its translation
/// key, as the validators of the event platform do, instead of the generic model state response.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class OutboxBindingErrorsAttribute : Attribute, IAsyncActionFilter, IOrderedFilter
{
    /// <summary>Gets the order: before the model state filter that "[ApiController]" adds at -2000.</summary>
    public int Order => -3000;

    /// <inheritdoc/>
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        return context.ModelState.IsValid ? next() : RefuseAsync(context);
    }

    private static async Task RefuseAsync(ActionExecutingContext context)
    {
        var translator = context.HttpContext.RequestServices.GetRequiredService<ITranslator>();
        var message = await translator.MessageAsync(OutboxValidationKeys.Value, "The value is not valid.", context.HttpContext.RequestAborted).ConfigureAwait(false);
        var fields = context.ModelState
            .Where(e => e.Value is { Errors.Count: > 0 })
            .Select(e => InvalidModelStateResponseFactory.NormalizeKey(e.Key))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        throw new RequestValidationException(fields.ToDictionary(f => f, _ => (IReadOnlyList<string>)[message], StringComparer.Ordinal))
        {
            MessageKeys = fields.ToDictionary(f => f, _ => (IReadOnlyList<string>)[OutboxValidationKeys.Value], StringComparer.Ordinal),
        };
    }
}
