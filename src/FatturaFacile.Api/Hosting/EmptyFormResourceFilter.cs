// <copyright file="EmptyFormResourceFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Gives a request without a content type an empty form, so that an upload sent with no body at all is refused by its
/// validation instead of failing while the action reads the form.
/// </summary>
public sealed class EmptyFormResourceFilter : IResourceFilter
{
    /// <inheritdoc/>
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var httpContext = context.HttpContext;
        if (string.IsNullOrEmpty(httpContext.Request.ContentType))
        {
            httpContext.Features.Set<IFormFeature>(new FormFeature(FormCollection.Empty));
        }
    }

    /// <inheritdoc/>
    public void OnResourceExecuted(ResourceExecutedContext context)
    {
        // Nothing to release: the form holds no file.
    }
}
