// <copyright file="ProblemResponseWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace FatturaFacile.Api.Errors;

/// <summary>
/// Writes <see cref="ProblemDescriptor"/> values as RFC 9457 problem details. The title is the localized status phrase
/// ("http.status_{status}") and the detail the localized message ("problems.{code}"); the stable code, the legacy
/// "success"/"message" pair and, for validation failures, the field errors are added as extensions.
/// </summary>
/// <param name="problemDetailsService">The problem details service.</param>
/// <param name="translator">The translator.</param>
public sealed class ProblemResponseWriter(IProblemDetailsService problemDetailsService, ITranslator translator)
{
    /// <summary>
    /// Writes the problem response, unless the response has already started.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="problem">The problem.</param>
    /// <param name="exception">The exception that caused the problem, if any.</param>
    /// <returns>A task that completes when the response is written.</returns>
    public Task WriteAsync(HttpContext context, ProblemDescriptor problem, Exception? exception = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(problem);
        return context.Response.HasStarted ? Task.CompletedTask : WriteCoreAsync(context, problem, exception);
    }

    /// <summary>
    /// Builds the problem details of a descriptor with the given texts.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="problem">The problem.</param>
    /// <param name="title">The title.</param>
    /// <param name="detail">The detail.</param>
    /// <returns>The problem details.</returns>
    internal static ProblemDetails Build(HttpContext context, ProblemDescriptor problem, string title, string detail)
    {
        var details = problem.Errors is { Count: > 0 } errors
            ? new HttpValidationProblemDetails(errors.ToDictionary(e => e.Key, e => e.Value.ToArray(), StringComparer.Ordinal))
            : new ProblemDetails();
        details.Status = problem.Status;
        details.Title = title;
        details.Detail = detail;
        details.Instance = context.Request.Path;
        details.Extensions["code"] = problem.Code;
        details.Extensions["message"] = detail;
        details.Extensions["success"] = false;
        foreach (var (name, value) in problem.Extensions ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            details.Extensions[name] = value;
        }

        return details;
    }

    /// <summary>
    /// Resolves the locale of the problem texts from the request culture feature, which survives the async flow of
    /// the localization middleware (the exception handler runs outside it, with the default thread culture).
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>The locale, or <see langword="null"/> to use the current UI culture.</returns>
    internal static LocaleCode? ResolveLocale(HttpContext context) =>
        LocaleCode.ResolveBestMatch(context.Features.Get<IRequestCultureFeature>()?.RequestCulture.UICulture.Name);

    private async Task WriteCoreAsync(HttpContext context, ProblemDescriptor problem, Exception? exception)
    {
        var locale = ResolveLocale(context);
        var title = await TranslateAsync("http.status_" + problem.Status.ToString(CultureInfo.InvariantCulture), locale, parameters: null, context.RequestAborted).ConfigureAwait(false)
            ?? ReasonPhrases.GetReasonPhrase(problem.Status);
        var detail = await TranslateAsync(problem.DetailKey ?? ("problems." + problem.Code), locale, problem.Parameters, context.RequestAborted).ConfigureAwait(false)
            ?? problem.Message;

        context.Response.StatusCode = problem.Status;
        if (problem.RetryAfterSeconds is { } retryAfter)
        {
            context.Response.Headers.RetryAfter = retryAfter.ToString(CultureInfo.InvariantCulture);
        }

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = Build(context, problem, title, detail),
            Exception = exception,
        }).ConfigureAwait(false);
    }

    private async Task<string?> TranslateAsync(string key, LocaleCode? locale, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken)
    {
        try
        {
            return await translator.TranslateAsync(key, locale, parameters, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The error response must never fail because the translation store is unavailable.
            return null;
        }
    }
}
