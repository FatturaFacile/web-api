// <copyright file="PersonalDataJournalMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Siem;

/// <summary>
/// Journals the successful requests of signed-in members on routes that carry personal data (nLPD / OFDo art. 4). A
/// failure of the journal never changes the response.
/// </summary>
/// <param name="next">The next middleware.</param>
/// <param name="logger">The logger.</param>
public sealed partial class PersonalDataJournalMiddleware(RequestDelegate next, ILogger<PersonalDataJournalMiddleware> logger)
{
    private static readonly Dictionary<string, string> Subjects = new(StringComparer.OrdinalIgnoreCase)
    {
        ["employees"] = "Employee",
        ["contacts"] = "Contact",
        ["customers"] = "Customer",
        ["patients"] = "Patient",
        ["payroll"] = "Payroll",
        ["users"] = "User",
    };

    /// <summary>Resolves what a request does with personal data.</summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">The request path.</param>
    /// <returns>The subject and the operation, or <see langword="null"/> when the request is not journaled.</returns>
    public static (string Type, string? Id, string Action)? Resolve(string method, string path)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(path);
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var subject = Array.FindIndex(segments, Subjects.ContainsKey);
        if (subject < 2 || !string.Equals(segments[0], "api", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var type = Subjects[segments[subject]];
        var rest = segments.Skip(subject + 1).ToList();
        var action = rest.Exists(s => s.Contains("export", StringComparison.OrdinalIgnoreCase)) ? DataAccessActions.Export : Operation(method);
        return action is null ? null : (type, rest.Find(s => Guid.TryParse(s, out _)), action);
    }

    /// <summary>Runs the request, then journals it.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return InvokeCoreAsync(context);
    }

    private static string? Operation(string method) => method.ToUpperInvariant() switch
    {
        "GET" or "HEAD" => DataAccessActions.Read,
        "PUT" or "PATCH" => DataAccessActions.Update,
        "DELETE" => DataAccessActions.Delete,
        _ => null,
    };

    private static bool IsJournaled(HttpContext context) => context.Response.StatusCode < StatusCodes.Status400BadRequest
        && context.RequestServices.GetRequiredService<IOptions<SiemOptions>>().Value.Enabled;

    [LoggerMessage(EventId = 3102, Level = LogLevel.Error, Message = "The personal data access could not be journaled")]
    private static partial void NotJournaled(ILogger logger, Exception exception);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The response is already produced.")]
    private async Task InvokeCoreAsync(HttpContext context)
    {
        await next(context).ConfigureAwait(false);
        var services = context.RequestServices;
        if (!IsJournaled(context)
            || Resolve(context.Request.Method, context.Request.Path.Value ?? string.Empty) is not { } access
            || services.GetRequiredService<ITenantProvider>().TenantId is not { } tenant
            || services.GetRequiredService<ICurrentUserService>().UserId is not { } actor)
        {
            return;
        }

        try
        {
            _ = await services.GetRequiredService<PersonalDataJournal>()
                .RecordAsync(tenant, actor, (access.Type, access.Id), access.Action, CancellationToken.None)
                .ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            NotJournaled(logger, exception);
        }
    }
}
