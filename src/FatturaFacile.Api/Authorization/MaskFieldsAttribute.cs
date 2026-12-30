// <copyright file="MaskFieldsAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Iam.Roles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Applies the field policies of the custom roles of the caller to the responses of a resource and lists the masked
/// fields in "meta.masked_fields". A request that filters, sorts or lists values by a restricted field is refused, since
/// its result would reveal the value.
/// </summary>
/// <param name="resource">The resource of the field policies.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class MaskFieldsAttribute(string resource) : Attribute, IAsyncActionFilter
{
    /// <summary>Gets the resource.</summary>
    public string Resource { get; } = resource;

    /// <inheritdoc/>
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        return ExecuteAsync(context, next);
    }

    private static bool Names(IQueryCollection query, string field) =>
        query.Any(pair => pair.Key.Contains(field, StringComparison.OrdinalIgnoreCase)
            || pair.Value.Any(v => v?.Contains(field, StringComparison.OrdinalIgnoreCase) == true));

    private async Task ExecuteAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var services = context.HttpContext.RequestServices;
        var guard = services.GetRequiredService<RoleRestrictionGuard>();
        var policies = await guard.RestrictedFieldsAsync(Resource, context.HttpContext.RequestAborted).ConfigureAwait(false);
        if (policies.Count > 0 && policies.Any(p => Names(context.HttpContext.Request.Query, p.Field)))
        {
            throw new Domain.Exceptions.ForbiddenAccessException();
        }

        var executed = await next().ConfigureAwait(false);
        if (policies.Count == 0 || executed.Result is not ObjectResult { Value: not null } result)
        {
            return;
        }

        var options = services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;
        var node = JsonSerializer.SerializeToNode(result.Value, result.Value.GetType(), options);
        if (node is not JsonObject body)
        {
            return;
        }

        var masked = FieldMasker.Apply(body["data"], policies);
        if (masked.Count == 0)
        {
            return;
        }

        if (body["meta"] is not JsonObject meta)
        {
            meta = [];
            body["meta"] = meta;
        }

        meta["masked_fields"] = new JsonArray([.. masked.Select(f => (JsonNode?)JsonValue.Create($"{Resource}.{f}"))]);
        executed.Result = new ObjectResult(body) { StatusCode = result.StatusCode };
    }
}
